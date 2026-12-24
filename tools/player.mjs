// Opens a web build in headless Chrome and presses its buttons with a finger or the keys.
import { mkdirSync, writeFileSync } from 'node:fs';
import { join } from 'node:path';
import { parseArgs } from 'node:util';
import { filmList } from './film.mjs';
import { openPage, sleep } from './web-smoke.mjs';

const LOOK_EVERY_MS = 60;

/**
 * Runs `play(game)` against the build named on the command line, and fails on any console error. The options:
 *   --keys            press the game's keys instead of the screen, on a computer's window
 *   --lang en         play in English
 *   --size 390x844    the size of the page
 *   --scale 2         pixels for each point, for sharp pictures
 *   --calm            ask for reduced motion
 *   --pictures <dir>  save a picture at each `game.picture(name)`
 *   --record <dir>    save every frame. Then: ffmpeg -f concat -i <dir>/frames.txt -vf fps=20 play.gif
 */
export async function run(play) {
  const { positionals: [buildDir], values: options } = parseArgs({
    allowPositionals: true,
    options: {
      keys: { type: 'boolean', default: false },
      lang: { type: 'string', default: 'zh' },
      size: { type: 'string' },
      scale: { type: 'string', default: '1' },
      calm: { type: 'boolean', default: false },
      pictures: { type: 'string' },
      record: { type: 'string' },
    },
  });
  if (!buildDir) {
    console.error('usage: node tools/play.mjs <buildDir> [--keys] [--lang en] [--size 390x844] [--pictures <dir>] [--record <dir>]');
    process.exitCode = 2;
    return;
  }

  let [width, height] = (options.size ?? (options.keys ? '1440x900' : '390x844')).split('x').map(Number);
  const screenNow = () => ({ width, height, deviceScaleFactor: Number(options.scale), mobile: !options.keys });
  const page = await openPage(buildDir, { readyText: '[unity-web] ready', query: `?probe&lang=${options.lang}`, screen: screenNow() });
  const state = async () => JSON.parse((await page.evaluate('window.gameState')) ?? 'null');

  async function until(what, test, timeoutMs = 5000) {
    const deadline = Date.now() + timeoutMs;
    for (;;) {
      const now = await state();
      if (now && test(now)) return now;
      if (Date.now() > deadline) throw new Error(`Waited ${timeoutMs / 1000} s for ${what}. The game says ${JSON.stringify(now)}`);
      await sleep(LOOK_EVERY_MS);
    }
  }

  async function touch({ x, y }) {
    await page.send('Input.dispatchTouchEvent', { type: 'touchStart', touchPoints: [{ x: x * width, y: y * height }] });
    await sleep(90);
    await page.send('Input.dispatchTouchEvent', { type: 'touchEnd', touchPoints: [] });
  }

  /** A finger that lands and lifts before the next frame. Unity then runs a frame inside its touch handler. */
  const quickTouch = ({ x, y }) => page.evaluate(`(() => {
    const canvas = document.querySelector('canvas')
    const finger = new Touch({ identifier: 9, target: canvas, clientX: ${x * width}, clientY: ${y * height} })
    const send = (type, touches) => canvas.dispatchEvent(new TouchEvent(type, { touches, targetTouches: touches, changedTouches: [finger], bubbles: true, cancelable: true }))
    send('touchstart', [finger])
    send('touchend', [])
  })()`);

  async function pressKey([key, code]) {
    for (const type of ['keyDown', 'keyUp']) {
      await page.send('Input.dispatchKeyEvent', { type, key, code: key, windowsVirtualKeyCode: code });
      await sleep(60);
    }
  }

  const game = {
    byKeys: options.keys,
    state,
    until,
    say: (text) => console.log(text),
    /** Presses the button for a choice, once the screen that has it is ready. `key` is what does the same with --keys. */
    async choose(choice, key, { quick = false } = {}) {
      const has = (now) => now.buttons.find((button) => button.choice === choice);
      const now = await until(`the button ${choice}`, (now) => now.ready && has(now));
      if (options.keys) return pressKey(key);
      return quick ? quickTouch(has(now)) : touch(has(now));
    },
    async picture(name) {
      if (options.pictures) await page.screenshot(join(options.pictures, `${name}.png`));
    },
    /** Turns the phone and turns it back, and checks that the screen fills it each time. A film stays as it is. */
    async turn() {
      if (options.keys || options.record) return;
      for (const name of ['turned', 'turned-back']) {
        [width, height] = [height, width];
        await page.resize(screenNow());
        await until('the screen to fill the turned phone', (now) => now.width > now.height === width > height);
        await sleep(300);
        await game.picture(name);
      }
      console.log('turned the phone and turned it back');
    },
  };

  async function record(dir) {
    mkdirSync(dir, { recursive: true });
    const frames = [];
    page.listen((method, { data, metadata, sessionId }) => {
      if (method !== 'Page.screencastFrame') return;
      const file = `${String(frames.length).padStart(5, '0')}.png`;
      writeFileSync(join(dir, file), Buffer.from(data, 'base64'));
      frames.push({ file, at: metadata.timestamp });
      // The last frames can arrive after the page has closed.
      page.send('Page.screencastFrameAck', { sessionId }).catch(() => {});
    });
    await page.send('Page.startScreencast', { format: 'png' });
    return async () => {
      await page.send('Page.stopScreencast');
      writeFileSync(join(dir, 'frames.txt'), filmList(frames));
      console.log(`${frames.length} frames in ${dir}`);
    };
  }

  try {
    if (options.pictures) mkdirSync(options.pictures, { recursive: true });
    if (options.calm) await page.send('Emulation.setEmulatedMedia', { features: [{ name: 'prefers-reduced-motion', value: 'reduce' }] });
    if (!(await page.waitUntilReady(60_000))) throw new Error('The page never became ready');
    await until('the title', (now) => now.step === 'Title' && now.ready);
    const stopRecording = options.record && (await record(options.record));
    await play(game);
    if (stopRecording) await stopRecording();
    if (page.errors.length) throw new Error(`${page.errors.length} console errors`);
    console.log(`played by ${options.keys ? 'keys' : 'touch'} at ${width} x ${height}, zero console errors`);
  } catch (error) {
    console.error(error.message);
    for (const line of page.errors) console.error(`console error: ${line}`);
    process.exitCode = 1;
  } finally {
    await page.close();
  }
}
