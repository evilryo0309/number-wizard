// Plays the web build in headless Chrome, by touch on a 390 px phone or with --keys on a computer. It thinks of a number
// and answers truthfully until the game finds it, then starts again and answers "higher" until no number is left. It turns the
// phone during the second guess.
//
//   node tools/play.mjs <buildDir> [--keys] [--lang en] [--size 390x844] [--calm] [--pictures <dir>] [--record <dir>]
import { run } from './player.mjs';
import { sleep } from './web-smoke.mjs';

const NUMBER = 731;
const KEYS = { Start: ['Enter', 13], Yes: ['Enter', 13], Again: ['Enter', 13], Higher: ['ArrowUp', 38], Lower: ['ArrowDown', 40] };

await run(async (game) => {
  const choose = (choice, options) => game.choose(choice, KEYS[choice], options);
  const answer = async (choice) => {
    const { tries } = await game.state();
    await choose(choice);
    return game.until('the next guess', (now) => now.step !== 'Asking' || now.tries > tries);
  };

  await sleep(1200);
  await game.picture('title');
  const { limits } = await game.state();
  if (!limits.includes('1000') || limits.includes('1001')) throw new Error(`The title says "${limits}"`);
  // The tap is quicker than a frame, which once stopped the page for good.
  await choose('Start', { quick: true });

  let now = await game.until('the first guess', ({ step }) => step === 'Asking');
  while (now.guess !== NUMBER) {
    if (now.tries > 10) throw new Error(`${now.tries} guesses and still not ${NUMBER}`);
    await sleep(900);
    if (now.tries === 1 || now.tries === 4) await game.picture(`guess-${now.tries}`);
    if (now.tries === 2) await game.turn();
    now = await answer(NUMBER > now.guess ? 'Higher' : 'Lower');
  }
  await sleep(900);
  await choose('Yes');
  const { tries } = await game.until('the end', ({ step }) => step === 'Found');
  game.say(`thought of ${NUMBER}, found in ${tries} guesses`);
  await sleep(1600);
  await game.picture('found');

  await choose('Again');
  await game.until('the title', ({ step }) => step === 'Title');
  await choose('Start');
  now = await game.until('the first guess', ({ step }) => step === 'Asking');
  while (now.step === 'Asking') now = await answer('Higher');
  if (now.step !== 'Stuck') throw new Error(`Always "higher" ended in ${now.step}`);
  game.say(`always answered "higher": the game says no number is left, after ${now.tries} guesses`);
  await sleep(900);
  await game.picture('stuck');
});
