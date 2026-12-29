# Chef Sprint

Cook to order in a 3D kitchen. You start with **60 seconds**. Each correct delivery adds time, up to the 60-second limit. How many dishes can you serve before the clock runs out?

**[Download the Windows demo](https://github.com/tungvuhoang/Chef-Sprint/releases/latest/download/ChefSprint-Windows-x64.zip)** · **[Watch gameplay (51 seconds)](docs/ChefSprint-Gameplay.mp4)**

[![A chef preparing a MEGA Burger, with pending orders on the left and the timer on the right](docs/images/gameplay.jpg)](docs/ChefSprint-Gameplay.mp4)

## Play

Download and extract `ChefSprint-Windows-x64.zip`, then open the `Chef Sprint` folder and run `Chef Sprint.exe`. The interface is in Vietnamese. Click **Chơi** to play, then press **E** to start the three-second countdown.

| Action | Keyboard |
| --- | --- |
| Move and face a counter | W / A / S / D |
| Pick up, put down, add to a plate or serve | E |
| Chop an ingredient on a cutting board | F, repeatedly |
| Pause or resume | Esc |

A new order appears every four seconds until four orders are waiting. You can serve any of them. Match the icons on the order card exactly to earn one point and a time bonus.

| Dish | Ingredients | Time bonus |
| --- | --- | ---: |
| Burger | Bread, cooked patty | +3 s |
| CheeseBurger | Bread, cooked patty, sliced cheese | +5 s |
| MEGA Burger | Bread, cooked patty, sliced cheese, sliced cabbage, sliced tomato | +8 s |
| Salad | Sliced cabbage, sliced tomato | +3 s |

For a Burger, put a raw patty on the stove and fetch a plate while it cooks. After five seconds, press **E** at the stove to add the cooked patty to your plate. Set the plate on an empty counter, grab bread with your free hands and add it to the plate. Pick up the finished dish and serve it at the counter marked with an arrow.

Choose **Cài đặt** in the pause menu to adjust music and sound effects. At the end of the round, **Chơi lại** starts another run. Your best delivery count is saved locally.

## Run from source

Install [Git LFS](https://git-lfs.com/) for the 3D models, textures, fonts and audio. Use **Unity 6.5 (6000.5.9f1)** with the Universal Render Pipeline.

```bash
git lfs install
git clone https://github.com/tungvuhoang/Chef-Sprint.git
cd Chef-Sprint
git lfs pull
```

Open the project in Unity Hub, let the packages import, then open [MainMenuScene](Assets/Scenes/MainMenuScene.unity) and press **Play**. For a Windows build, install Windows Build Support and select Windows x86-64 in **File → Build Profiles**.

## Implementation

- [Player](Assets/Scripts/Player.cs) uses a raycast to select the counter the chef faces. [BaseCounter](Assets/Scripts/BaseCounter.cs) defines the interactions that each station implements.
- [CuttingCounter](Assets/Scripts/CuttingCounter.cs) counts individual cuts. [StoveCounter](Assets/Scripts/StoveCounter.cs) tracks cooking and burning separately, so the chef can prepare other ingredients while the patty cooks.
- [PlateKitchenObject](Assets/Scripts/PlateKitchenObject.cs) rejects duplicate ingredients. [DeliveryManager](Assets/Scripts/DeliveryManager.cs) matches the plate to a pending [recipe](Assets/ScriptableObjects/DeliveryRecipeSO) regardless of ingredient order.
- [GameManager](Assets/Scripts/GameManager.cs) controls the countdown, round timer and pause state. [HighScore](Assets/Scripts/HighScore.cs) stores the best result with Unity's `PlayerPrefs`.

The gameplay video shows two deliveries, a MEGA Burger and a CheeseBurger. It uses automated keyboard input in a separate capture build and the game's sound effects.
