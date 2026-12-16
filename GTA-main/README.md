# GTA-Style Open-World Prototype

A modular, extensible GTA-style open-world prototype built in Unity with third-person player control, drivable vehicles, AI pedestrians, minimap, and day/night cycle.

## Project Structure

```
Assets/
├── Input/
│   └── PlayerInputActions.inputactions    # Unity Input System actions
├── Materials/                             # Placeholder materials
├── Prefabs/
│   ├── NPC/                               # Pedestrian prefabs
│   ├── Player/                            # Player prefab
│   ├── Vehicle/                           # Vehicle prefabs
│   └── World/                             # World objects (buildings, props)
├── Scenes/                                # Game scenes
├── Scripts/
│   ├── NPC/
│   │   ├── PedestrianAI.cs                # AI controller for pedestrians
│   │   └── WaypointSystem.cs              # Waypoint management
│   ├── Player/
│   │   ├── ThirdPersonController.cs       # Player movement controller
│   │   ├── PlayerInteraction.cs           # Vehicle enter/exit
│   │   └── PlayerCamera.cs                # Third-person camera
│   ├── UI/
│   │   ├── Minimap.cs                     # Minimap controller
│   │   └── MinimapIcon.cs                 # Minimap icon handler
│   ├── Utils/
│   │   ├── GameManager.cs                 # Main game manager
│   │   └── InputHandler.cs                # Input system manager
│   ├── Vehicle/
│   │   ├── CarController.cs               # Vehicle physics controller
│   │   └── VehicleCamera.cs               # Vehicle follow camera
│   └── World/
│       ├── DayNightCycle.cs               # 24-hour day/night system
│       └── StreetLightController.cs       # Automatic streetlight control
```

## Setup Instructions

### Prerequisites

- Unity 2021.3 LTS or later
- Unity Input System package (Window > Package Manager > Input System)

### Step 1: Import Input System

1. Open Unity Package Manager (Window > Package Manager)
2. Switch to "Unity Registry"
3. Search for "Input System"
4. Click "Install"

### Step 2: Create the Scene

1. Create a new scene: `Assets/Scenes/MainScene.unity`
2. Set up the scene:
   - Add a Plane (GameObject > 3D Object > Plane) - scale to 10x10 for ground
   - Add a Directional Light (GameObject > Light > Directional Light) - this will be the sun

### Step 3: Set Up Layers

1. Go to Edit > Project Settings > Tags and Layers
2. Add the following layers:
   - `Player` (Layer 6)
   - `Vehicle` (Layer 7)
   - `NPC` (Layer 8)
   - `Ground` (Layer 9)
   - `Minimap` (Layer 10)

### Step 4: Create the Player

1. **Create Player GameObject:**
   - Create empty GameObject: `Player`
   - Tag: `Player`
   - Layer: `Player`
   - Position: (0, 1, 0)

2. **Add Components:**
   - `CharacterController` component
   - `ThirdPersonController` script
   - `PlayerInteraction` script
   - `PlayerCamera` script

3. **Add Player Model:**
   - Create a child GameObject: `PlayerModel`
   - Add a Capsule (GameObject > 3D Object > Capsule) as placeholder
   - Scale: (1, 2, 1)
   - Position relative to parent: (0, 0, 0)

4. **Configure ThirdPersonController:**
   - Walk Speed: 3
   - Run Speed: 6
   - Jump Height: 2
   - Ground Layer: Select `Ground` layer
   - Camera Target: Assign Main Camera (created in next step)

5. **Configure PlayerInteraction:**
   - Interaction Range: 2
   - Interaction Layer: Select `Vehicle` layer

### Step 5: Set Up Camera

1. **Main Camera Setup:**
   - Rename Main Camera to `PlayerCamera`
   - Add `PlayerCamera` script
   - Set Target: Drag Player GameObject
   - Position: (0, 5, -5) initially (script will handle positioning)

2. **Minimap Camera Setup:**
   - Create new Camera: `MinimapCamera`
   - Position: (0, 50, 0)
   - Rotation: (90, 0, 0)
   - Projection: Orthographic
   - Size: 50
   - Culling Mask: Select only `Minimap` layer
   - Clear Flags: Solid Color (dark gray)
   - Depth: 1 (higher than main camera)

### Step 6: Create the Vehicle

1. **Create Vehicle GameObject:**
   - Create empty GameObject: `Car`
   - Tag: `Untagged`
   - Layer: `Vehicle`
   - Position: (5, 0.5, 0)

2. **Add Components:**
   - `Rigidbody` component
     - Mass: 1500
     - Drag: 0.3
     - Angular Drag: 3
   - `CarController` script
   - `VehicleCamera` script (disabled by default)

3. **Create Vehicle Model:**
   - Create child GameObject: `CarBody`
   - Add a Cube (GameObject > 3D Object > Cube)
   - Scale: (2, 1, 4)
   - Position: (0, 0.5, 0)

4. **Set Up Wheel Colliders:**
   - Create 4 empty GameObjects as children: `FrontLeftWheel`, `FrontRightWheel`, `RearLeftWheel`, `RearRightWheel`
   - Position them at wheel locations relative to car body
   - Add `WheelCollider` component to each
   - Configure Wheel Colliders:
     - Radius: 0.3
     - Suspension Distance: 0.3
     - Mass: 20

5. **Create Wheel Meshes:**
   - Create 4 Cylinders as children of wheel GameObjects
   - Rotate: (0, 0, 90) to lay flat
   - Scale: (0.6, 0.2, 0.6)

6. **Configure CarController:**
   - Assign all 4 Wheel Colliders
   - Assign all 4 Wheel Meshes
   - Motor Torque: 1500
   - Brake Torque: 3000
   - Max Steer Angle: 30

7. **Set Up Vehicle Camera:**
   - Create empty GameObject: `VehicleCamera`
   - Add Camera component
   - Add `VehicleCamera` script
   - Set Target: Drag Car GameObject
   - Offset: (0, 5, -10)
   - Disable camera initially

### Step 7: Create City Block

1. **Ground:**
   - Scale the Plane to (10, 1, 10)
   - Layer: `Ground`
   - Add a material (create gray material in Materials folder)

2. **Roads:**
   - Create Cubes for roads
   - Scale: (8, 0.1, 2) for main road
   - Position: (0, 0.05, 0)
   - Material: Dark gray/black

3. **Buildings:**
   - Create 4-6 simple building cubes
   - Scale: (3, 5, 3) each
   - Position around the road
   - Add different colored materials

4. **Sidewalks:**
   - Create thin cubes along roads
   - Scale: (0.5, 0.1, 8)
   - Material: Light gray

5. **Street Lights:**
   - Create simple street light prefabs:
     - Pole: Thin cylinder
     - Light: Sphere with Light component
   - Position along roads
   - Add `StreetLightController` script to a parent GameObject
   - Assign all light components to the script

### Step 8: Set Up NavMesh for NPCs

1. **Bake NavMesh:**
   - Select all ground/road objects
   - Window > AI > Navigation
   - Click "Bake" tab
   - Click "Bake" button
   - Ensure roads and sidewalks are walkable

2. **Create NavMesh Agent Areas:**
   - In Navigation window, set areas for different surfaces if needed

### Step 9: Create NPC Pedestrians

1. **Create Pedestrian Prefab:**
   - Create empty GameObject: `Pedestrian`
   - Layer: `NPC`
   - Add `NavMeshAgent` component
     - Radius: 0.5
     - Height: 2
     - Speed: 2
   - Add `PedestrianAI` script
   - Add `Animator` component (create Animator Controller later)

2. **Add Pedestrian Model:**
   - Create child: `PedestrianModel`
   - Add Capsule as placeholder
   - Scale: (0.8, 2, 0.8)

3. **Create Waypoints:**
   - Create empty GameObject: `WaypointGroup`
   - Add `WaypointSystem` script
   - Create child GameObjects for waypoints (4-6 waypoints)
   - Position waypoints around the city block
   - Assign waypoints array in WaypointSystem

4. **Configure PedestrianAI:**
   - Assign waypoints array
   - Walk Speed: 2
   - Detection Radius: 5
   - Avoidance Radius: 3
   - Avoidance Layers: Select `Vehicle` and `Player` layers

5. **Duplicate Pedestrians:**
   - Create 3-5 pedestrian instances
   - Give each different waypoint groups

### Step 10: Set Up Minimap UI

1. **Create Canvas:**
   - GameObject > UI > Canvas
   - Name: `MinimapCanvas`
   - Render Mode: Screen Space - Overlay

2. **Create Minimap Panel:**
   - Right-click Canvas > UI > Image
   - Name: `MinimapPanel`
   - Anchor: Top Right
   - Position: (-100, -100, 0)
   - Size: (200, 200)
   - Color: Semi-transparent black

3. **Create Minimap RawImage:**
   - Right-click MinimapPanel > UI > Raw Image
   - Name: `MinimapView`
   - Stretch to fill parent

4. **Create Render Texture:**
   - Assets > Create > Render Texture
   - Name: `MinimapRenderTexture`
   - Size: 512x512
   - Assign to MinimapCamera's Target Texture

5. **Assign Render Texture:**
   - Assign `MinimapRenderTexture` to MinimapView's Texture

6. **Create Player Icon:**
   - Right-click MinimapPanel > UI > Image
   - Name: `PlayerIcon`
   - Size: (20, 20)
   - Color: Green
   - Add `MinimapIcon` script
   - Set Target: Player GameObject

7. **Add Minimap Script:**
   - Add `Minimap` script to MinimapPanel
   - Assign MinimapRect: MinimapPanel RectTransform
   - Assign PlayerIcon: PlayerIcon RectTransform
   - Assign MinimapCamera: MinimapCamera
   - Map Scale: 50
   - Minimap Layer: Select `Minimap` layer

### Step 11: Set Up Day/Night Cycle

1. **Create DayNightCycle GameObject:**
   - Create empty GameObject: `DayNightCycle`
   - Add `DayNightCycle` script

2. **Configure DayNightCycle:**
   - Assign Sun: Directional Light
   - Day Duration Minutes: 24 (real-time minutes for full cycle)
   - Start Time: 12 (noon)
   - Auto Start: true

3. **Create Gradients:**
   - Sun Color: Yellow (day) to Orange (sunset) to Black (night)
   - Ambient Color: Light blue (day) to Dark blue (night)
   - Skybox Tint: Light (day) to Dark (night)

4. **Configure Street Lights:**
   - Select StreetLightController GameObject
   - Assign DayNightCycle reference
   - Turn On Time: 18 (6 PM)
   - Turn Off Time: 6 (6 AM)

### Step 12: Set Up Input System

1. **Import Input Actions:**
   - The `PlayerInputActions.inputactions` file is already created
   - In Unity, select the file
   - Click "Generate C# Class" in Inspector (optional but recommended)

2. **Create InputHandler:**
   - Create empty GameObject: `InputHandler`
   - Add `InputHandler` script
   - Assign Input Actions: Drag `PlayerInputActions` asset

3. **Set Up Player Input:**
   - Select Player GameObject
   - Add `PlayerInput` component (from Input System)
   - Assign Actions: `PlayerInputActions`
   - Default Map: `Player`
   - Behavior: Invoke Unity Events

4. **Connect Input Events:**
   - In PlayerInput component, connect events:
     - Move → ThirdPersonController.OnMove
     - Run → ThirdPersonController.OnRun
     - Jump → ThirdPersonController.OnJump
     - Interact → PlayerInteraction.OnInteract

### Step 13: Set Up GameManager

1. **Create GameManager:**
   - Create empty GameObject: `GameManager`
   - Add `GameManager` script

2. **Assign References:**
   - Player Controller: Drag Player GameObject
   - Player Interaction: Drag Player GameObject
   - Day Night Cycle: Drag DayNightCycle GameObject
   - Minimap: Drag MinimapPanel GameObject
   - Player Camera: Drag PlayerCamera
   - Vehicle Camera: Drag VehicleCamera GameObject

### Step 14: Configure Tags and Physics

1. **Set Tags:**
   - Player: Tag as `Player`
   - Car: Tag as `Untagged` (or create `Vehicle` tag)

2. **Set Physics Layers:**
   - Ensure Player layer doesn't collide with NPC layer
   - Vehicles should collide with everything

3. **Set Up Colliders:**
   - Add Colliders to buildings (Box Colliders)
   - Ensure ground has collider
   - Vehicles need colliders for interaction detection

### Step 15: Final Setup

1. **Set PlayerCamera Target:**
   - Select PlayerCamera
   - Assign Target: Player GameObject

2. **Set Minimap Player Reference:**
   - Select MinimapPanel
   - Assign Player: Player GameObject

3. **Test Scene:**
   - Press Play
   - Test player movement (WASD, Shift to run, Space to jump)
   - Walk near car and press E to enter
   - Drive with WASD (W=accelerate, S=brake, A/D=steer)
   - Press E to exit vehicle
   - Watch NPCs walk around
   - Observe day/night cycle
   - Check minimap

## Controls

### Player Controls
- **WASD** - Move
- **Left Shift** - Run
- **Space** - Jump
- **E** - Interact/Enter Vehicle
- **Mouse** - Look around (if using mouse look)

### Vehicle Controls
- **W** - Accelerate
- **S** - Brake/Reverse
- **A/D** - Steer Left/Right
- **E** - Exit Vehicle

## Extending the Project

### Adding New Vehicles
1. Duplicate Car prefab
2. Modify model and wheel positions
3. Adjust CarController settings (torque, steering, etc.)

### Adding More NPCs
1. Duplicate Pedestrian prefab
2. Create new waypoint groups
3. Assign to PedestrianAI

### Adding Buildings
1. Create building models
2. Add to scene
3. Ensure NavMesh is updated
4. Add to Minimap layer if needed

### Customizing Day/Night Cycle
- Adjust `dayDurationMinutes` for faster/slower cycle
- Modify gradients for different color schemes
- Add weather effects in DayNightCycle script

## Troubleshooting

### Player Not Moving
- Check CharacterController is enabled
- Verify Input System is installed
- Check Input Actions are assigned

### Vehicle Not Driving
- Ensure Wheel Colliders are assigned
- Check Rigidbody settings
- Verify input is connected

### NPCs Not Moving
- Check NavMesh is baked
- Verify NavMeshAgent is on pedestrian
- Ensure waypoints are assigned

### Minimap Not Showing
- Check Render Texture is assigned
- Verify MinimapCamera is rendering
- Ensure UI Canvas is set up correctly

### Day/Night Not Working
- Check DayNightCycle script is running
- Verify sun/moon lights are assigned
- Check gradients are set up

## Notes

- All scripts use namespaces for organization
- Input System is used throughout (not legacy Input)
- Code is modular and easily extensible
- Prefabs should be created for all reusable objects
- NavMesh must be rebaked when world geometry changes

## License

This is a prototype project for learning and development purposes.

