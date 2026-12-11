Overview of the Game
The idea of the project is a show jumping simulation game. The player guides a horse around a riding arena using keyboard controls, clearing a variety of obstacles while navigating different course combinations. The goal of the game is to successfully complete the jumping course with as few penalties as possible by clearing the fences cleanly without knocking them down.
Genre of the game is a sports and skill-based simulation game.

Link to video presentation: https://youtu.be/ZBKLqWSxztc 

Link to Game Poster: https://canva.link/s21yn8be9qxgy67 

The main parts of the game are:
•	Player – Horse, controlled with the keyboard using WASD for steering, controlling speed and gaits, and backing up, as well as the Spacebar for jumping.

•	Camera – Features both a follow camera, zoom and an orbit camera controlled with the mouse, allowing the player to look around and line up jumps from different angles.

•	Obstacles – A wide variety of show jumping fences arranged in a course combination around the arena. The jumps have 
physics-based collisions, allowing the horse to knock down the poles upon impact.

•	Arena – A closed-off sand riding arena surrounded by a fence where the player can freely move and approach the jumps. The player cannot exit the arena.

Game features:

•	Numerous jumping possibilities within a single course layout that can be ridden and combined in many different ways.

•	Dynamic physics on the obstacles, allowing poles to fall realistically if the horse hits them.

•	Freedom to ride, reverse, and experiment with jumps and gaits at the player's own pace. Scores, timers, or fault tracking remain to be implemented in the game.

Running It
1.	Download Unity >= 6000.6.2f1
2.	Clone or Download the project
3.	The game requires a computer with a mouse and keyboard

Project Parts

Scripts

•	HorseController – used for controlling the horse's speed, steering, reversing, jumping mechanics, and triggering animations.

•	FollowCamera – used for keeping the camera smoothly following behind the horse as it moves around the arena.

•	OrbitCamera – used for rotating the camera around the horse with the mouse to get a better view of the obstacles.

•	JumpCollision – used for detecting collisions between the horse and the jumps, allowing the poles to fall down when hit.

Models & Prefabs

•	A 3D model of the horse with movement animations downloaded from the Unity Asset Store, paired with a custom jump animation created specifically for the project. (https://assetstore.unity.com/packages/3d/characters/animals/mammals/stylized-low-poly-animated-horse-pack-137631?srsltid=AY6E962nCTlyZTJQYUvjrPyMlCdcJ-Wl7aA2cox7MchJ0lXcYOkZndoH) 

•	Show jumping obstacles and the surrounding arena fence built directly in Unity using primitives.

•	A sand texture downloaded from the web applied to the riding arena floor. ( https://polyhaven.com/a/dense_sand) 
________________________________________
Time Management

Task	Time it Took (in hours)

Setting up Unity, making a project in GitHub	0.5

Research and conceptualization of game idea	0.5

Searching for 3D models - Horse	1.5

Building 3D models from scratch -Sand, fence, jumps	2.5

Making camera movement controls and initial testing	2.5

Player movement	8

Combining player movement with camera orientation, bugfixing	1.5

Making poles fall down when the horse touches them	2

Making the horse spawn the right place	3

Making jumping work with jump animation	2

Horse jump animation	3

Collisions with the horse and the poles	0.5

Playtesting and bugfixing fringe cases in rigidbody incorrect physics	3

Code documentation	0.5

Making readme	3

All	34


