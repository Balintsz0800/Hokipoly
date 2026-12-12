# Hokipoly

A Monopoly-like party game you play with friends over LAN (2–6 players). Roll the dice, buy weird places like Grimace shake shop and Touch grass valley, charge your friends rent, and try not to go bankrupt. Last one standing wins.

## How to test

1. Download the 0.1 release
2. Extract
3. Run the game
4. On one instance click host
5. On the other instance connect to 127.0.0.1
6. Play!

## How to play

One person hosts, everyone else joins with their IP. Pick a token, hit Ready, and the host starts the game.

On your turn you roll two dice and move. You can buy free properties, you pay rent on other people's, and you collect H 200 every time you pass Start. There are also cards, taxes, jail, and the Finder, which lets you jump to any tile you want.

## How it was made

Made in Unity 6. Multiplayer runs on LiteNetLib, with the host acting as the server, so nobody can cheat their money. The dice are real physics dice that get nudged onto the numbers the server rolled. Models were made in Blender and sprites in Aseprite.

## AI use

We used AI tools to help speed up development, mainly for finding bugs and writing parts of the code. We reviewed, tested and adjusted everything ourselves.

## Status

Still very much unfinished. Houses, trading and loans are coming in the bonus weeks.
