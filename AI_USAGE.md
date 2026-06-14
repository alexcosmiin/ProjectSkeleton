# AI Usage

## Tools Used
- Gemini 3.1 Pro (High) (inside an agentic IDE)

## How I used it
- I used it to help me figure out the heavy algorithms, like how to rotate the tetris pieces properly and how to check if lines are full so I can clear them.
- I also used it to quickly generate the boilerplate code for my items and some structural stuff for the shop.
- Whenever I got stuck with a bug (like the ghost piece not showing up right), I asked the AI to find the issue.
- I also had the AI write simple Romanian comments for the code where I forgot to add them myself, so the code is easier to read.

## Fully AI-Generated Parts
I marked the heavy algorithmic parts that the AI generated with `// AI-generated` and `// end AI-generated` tags. The rest of the structure and OOP design is mine.

Here are the parts marked:
- **`Rendering/BitmapFont.cs`** & **`Rendering/UIRenderer.cs`**: The logic that draws shapes and text on the screen, since I am allowed to use AI for rendering logic.
- **`Tetromino.cs`**: The big 3D array (`ShapeData`) that holds all the coordinates for the rotations.
- **`Board.cs`**: The `ClearFullLines` method and `ApplyGravityWell` method.
- **`GameEngine.cs`**: The `MovePieceDown` and `LockPiece` logic, plus the `RenderPlaying` method that draws the board.
- **`SaveManager.cs`**: The two methods that handle the JSON save/load.