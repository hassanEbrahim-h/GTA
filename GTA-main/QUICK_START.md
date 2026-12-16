# Quick Start Guide - Get Playing in 10 Minutes

Follow these steps in order to get a basic playable prototype running quickly.

## Step 1: Open Unity and Create Scene

1. Open Unity Hub
2. Open the project (or Add project if not already added)
3. Create a new scene: `File > New Scene > Basic (Built-in)`
4. Save scene: `File > Save As > Assets/Scenes/MainScene.unity`

## Step 2: Set Up Ground

1. Select the Main Camera and delete it (we'll create a new one)
2. Create ground: `GameObject > 3D Object > Plane`
3. Rename to "Ground"
4. Scale: (10, 1, 10) in Transform
5. Position: (0, 0, 0)
6. In Inspector, set Layer to "Default" (we'll use this as Ground layer)

## Step 3: Create Layers (IMPORTANT!)

1. `Edit > Project Settings > Tags and Layers`
2. Expand "Layers"
3. Set:
   - User Layer 6: `Player`
   - User Layer 7: `Vehicle`
   - User Layer 8: `NPC`
   - User Layer 9: `Ground`
   - User Layer 10: `Minimap`

## Step 4: Create Simple Player (5 minutes)

1. **Create Player GameObject:**
   - `GameObject > Create Empty` → Name: "Player"
   - Tag: `Player` (create tag if needed)
   - Layer: `Player`
   - Position: (0, 1, 0)

2. **Add Components:**
   - `Add Component > Character Controller`
   - `Add Component > Scripts > Player > ThirdPersonController`
   - `Add Component > Scripts > Player > PlayerInteraction`
   - `Add Component > Scripts > Player > PlayerCamera`

3. **Create Player Model:**
   - Right-click Player → `3D Object > Capsule`
   - Name: "PlayerModel"
   - Scale: (1, 2, 1)
   - Position: (0, 0, 0) relative to parent

4. **Configure ThirdPersonController:**
   - Walk Speed: 3
   - Run Speed: 6
   - Jump Height: 2
   - Ground Layer: Select "Ground" (or leave as "Everything" for now)

5. **Configure PlayerInteraction:**
   - Interaction Range: 2
   - Interaction Layer: Select "Vehicle" layer mask

## Step 5: Create Simple Car (5 minutes)

1. **Create Car GameObject:**
   - `GameObject > Create Empty` → Name: "Car"
   - Layer: `Vehicle`
   - Position: (5, 0.5, 0)

2. **Add Components:**
   - `Add Component > Rigidbody`
     - Mass: 1500
     - Drag: 0.3
     - Angular Drag: 3
   - `Add Component > Box Collider` (for interaction detection)
     - Size: (2, 1, 4)
   - `Add Component > Scripts > Vehicle > CarController`

3. **Create Car Body:**
   - Right-click Car → `3D Object > Cube`
   - Name: "CarBody"
   - Scale: (2, 1, 4)
   - Position: (0, 0.5, 0)

4. **Create Wheel Colliders (IMPORTANT!):**
   - Right-click Car → Create Empty → Name: "FrontLeftWheel"
     - Position: (-0.8, 0.3, 1.2)
     - `Add Component > Wheel Collider`
     - Radius: 0.3, Suspension Distance: 0.3
   - Duplicate 3 times: FrontRightWheel, RearLeftWheel, RearRightWheel
   - FrontRightWheel position: (0.8, 0.3, 1.2)
   - RearLeftWheel position: (-0.8, 0.3, -1.2)
   - RearRightWheel position: (0.8, 0.3, -1.2)

5. **Create Wheel Meshes:**
   - For each wheel GameObject, add child: `3D Object > Cylinder`
   - Rotate: (0, 0, 90)
   - Scale: (0.6, 0.2, 0.6)

6. **Configure CarController:**
   - Assign all 4 Wheel Colliders to their slots
   - Assign all 4 Wheel Meshes to their slots
   - Motor Torque: 1500
   - Brake Torque: 3000
   - Max Steer Angle: 30

## Step 6: Set Up Camera

1. **Create Player Camera:**
   - `GameObject > Camera` → Name: "PlayerCamera"
   - Position: (0, 5, -5)
   - Add Component: `Scripts > Player > PlayerCamera`
   - Set Target: Drag Player GameObject

2. **Create Minimap Camera (Optional for now):**
   - `GameObject > Camera` → Name: "MinimapCamera"
   - Position: (0, 50, 0)
   - Rotation: (90, 0, 0)
   - Projection: Orthographic
   - Size: 50
   - Depth: 1

## Step 7: Set Up Input System

1. **Install Input System:**
   - `Window > Package Manager`
   - Switch to "Unity Registry"
   - Search "Input System"
   - Click "Install"
   - When prompted, click "Yes" to disable old Input Manager

2. **Set Up Input Actions:**
   - The `PlayerInputActions.inputactions` file is already created
   - Select it in Project window
   - In Inspector, click "Generate C# Class" (optional but recommended)

3. **Create InputHandler:**
   - `GameObject > Create Empty` → Name: "InputHandler"
   - Add Component: `Scripts > Utils > InputHandler`
   - Assign Input Actions: Drag `PlayerInputActions` asset

4. **Set Up Player Input:**
   - Select Player GameObject
   - `Add Component > Player Input` (from Input System)
   - Actions: Drag `PlayerInputActions`
   - Default Map: Player
   - Behavior: Invoke Unity Events

5. **Connect Input Events:**
   - In PlayerInput component, expand "Player" events
   - Move → Drag Player → ThirdPersonController.OnMove
   - Run → Drag Player → ThirdPersonController.OnRun
   - Jump → Drag Player → ThirdPersonController.OnJump
   - Interact → Drag Player → PlayerInteraction.OnInteract

## Step 8: Create GameManager

1. `GameObject > Create Empty` → Name: "GameManager"
2. Add Component: `Scripts > Utils > GameManager`
3. Assign references:
   - Player Controller: Drag Player
   - Player Interaction: Drag Player
   - Player Camera: Drag PlayerCamera
   - Vehicle Camera: Leave empty for now (we'll add later)

## Step 9: Test Basic Movement

1. **Press Play**
2. You should be able to:
   - Move with WASD
   - Run with Left Shift
   - Jump with Space
   - Look around with Mouse (if PlayerCamera is set up)

## Step 10: Test Vehicle Entry

1. Walk near the car (within 2 units)
2. Press E to enter
3. You should be able to:
   - Drive with W (accelerate), S (brake), A/D (steer)
   - Press E to exit

## Troubleshooting

**Player doesn't move:**
- Check CharacterController is enabled
- Verify Input System is installed
- Check PlayerInput component is on Player

**Can't enter vehicle:**
- Make sure car has Box Collider
- Check car's layer is "Vehicle"
- Verify PlayerInteraction Interaction Layer includes Vehicle

**Car doesn't drive:**
- Check all Wheel Colliders are assigned
- Verify Rigidbody is on Car
- Make sure InputHandler is in scene

## Next Steps (After Basic Setup Works)

1. Add NavMesh for NPCs (Window > AI > Navigation > Bake)
2. Create pedestrian NPCs with waypoints
3. Set up minimap UI
4. Add day/night cycle
5. Create city block with buildings

---

**Need help?** Check the full README.md for detailed instructions on each system.

