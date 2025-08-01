# 2D Platformer with Grappling Hook - Unity Example

A minimal working example of a 2D platformer in Unity featuring a mouse-controlled grappling hook system.

## Project creation prompt

I want to create a small example of a 2D platformer in Unity, where there's a grappling hook that the player can shoot.  The grappling hook gets shot when the player clicks the left mouse, and shoots towards wherever the mouse is at when the player clicks the left button.  It then attaches to whatever the grappling hook hits (if it does), and pulls the player to that point
Can you think deeply, and create a minimal working example of this in Unity?


## Features

- **Mouse-Controlled Grappling Hook**: Left mouse click shoots the hook toward cursor position
- **Realistic Physics**: Uses Unity's DistanceJoint2D for authentic rope mechanics
- **Visual Rope Rendering**: LineRenderer component shows rope connection between player and hook
- **Basic Platformer Movement**: WASD movement with Space bar jumping
- **Surface Attachment**: Hook attaches to any surface it collides with and pulls the player
- **Hook Release**: Left click again releases the active grappling hook

## Implementation Overview

### Core Scripts

1. **PlayerController.cs** - Main player logic
   - Basic WASD movement with Rigidbody2D physics
   - Left mouse click detection and hook shooting
   - Mouse position to world coordinate conversion
   - Grappling hook state management
   - Physics joint creation for rope mechanics

2. **GrapplingHook.cs** - Hook projectile behavior
   - Straight-line projectile movement using physics forces
   - Surface collision detection and attachment
   - Distance-based auto-release for missed shots
   - Communication with PlayerController for attachment events

3. **RopeRenderer Integration** - Visual rope system
   - LineRenderer component for rope visualization
   - Real-time rope position updates
   - Show/hide rope based on hook state

### Technical Implementation

- **Mouse Targeting**: Converts screen space mouse position to world coordinates for accurate hook direction
- **Physics Joints**: Uses DistanceJoint2D to create realistic rope physics between player and hook
- **Projectile Physics**: Hook uses AddForce for smooth projectile movement with configurable speed
- **Collision System**: Proper collision layers and physics materials for consistent behavior
- **State Management**: Clean hook active/inactive state handling with proper cleanup

## Unity Setup Instructions

### 1. Scene Setup
- Create a new 2D scene
- Add ground platforms using Sprites with BoxCollider2D components
- Tag all ground objects as "Ground"
- Position Main Camera to view the play area

### 2. Player GameObject Setup
Create a GameObject named "Player" with these components:
- **SpriteRenderer**: Assign your player sprite
- **BoxCollider2D**: Size to match sprite bounds
- **Rigidbody2D**: Configure for platformer physics
- **PlayerController**: Attach the script
- **LineRenderer**: For rope visualization

**PlayerController Configuration:**
- Move Speed: 5
- Jump Force: 10
- Hook Speed: 15
- Grappling Hook Prefab: [Assign the hook prefab]
- Hook Spawn Point: [Create and assign child GameObject]
- Rope Renderer: [Assign LineRenderer component]

**Child GameObject "HookSpawnPoint":**
- Empty GameObject positioned at player center
- This determines where hooks spawn from

### 3. Grappling Hook Prefab
Create a prefab with these components:
- **SpriteRenderer**: Small hook/projectile sprite
- **CircleCollider2D**: Radius ~0.2
- **Rigidbody2D**: Mass 0.5, Gravity Scale 0 (for straight trajectory)
- **GrapplingHook**: Attach the script

### 4. LineRenderer Configuration
- Material: Create a simple colored material
- Width: 0.1
- Position Count: 2
- Use World Space: True
- Initially disabled (script controls visibility)

### 5. Physics Materials (Recommended)
Create Physics Materials 2D:
- **Player Material**: Friction 0.4, Bounciness 0
- **Hook Material**: Friction 0, Bounciness 0.2
- **Ground Material**: Friction 0.6, Bounciness 0

## Controls

- **WASD/Arrow Keys**: Move player left/right
- **Space Bar**: Jump (only when grounded)
- **Left Mouse Button**: Shoot grappling hook toward mouse cursor
- **Left Mouse Button** (while hook active): Release grappling hook

## Component Configuration Reference

### Player Rigidbody2D Settings
```
Body Type: Dynamic
Mass: 1
Linear Drag: 1
Angular Drag: 5
Gravity Scale: 3
Freeze Rotation Z: True
```

### Hook Rigidbody2D Settings
```
Body Type: Dynamic
Mass: 0.5
Linear Drag: 0
Angular Drag: 0
Gravity Scale: 0
Collision Detection: Continuous
```

## Troubleshooting

| Issue | Solution |
|-------|----------|
| Hook doesn't shoot | Check that grapplingHookPrefab is assigned in PlayerController |
| Rope doesn't appear | Verify LineRenderer is properly configured and assigned |
| Player doesn't get pulled | Ensure DistanceJoint2D is being created (check console for errors) |
| Hook passes through objects | Verify all colliders are properly set up on surfaces |
| Player can't move | Check Rigidbody2D constraints aren't freezing position |

## File Structure

```
gametest/
├── PlayerController.cs              # Main player movement and grappling logic
├── GrapplingHook.cs                # Hook projectile behavior
├── Unity_Setup_Instructions.txt    # Detailed Unity configuration steps
├── Component_Configuration.txt     # Component settings reference
└── README.md                       # This file
```

## How It Works

1. **Hook Shooting**: Player clicks left mouse button, script converts mouse screen position to world coordinates, calculates direction vector, and instantiates hook prefab with velocity toward target
2. **Hook Travel**: Hook moves in straight line using Rigidbody2D physics until it hits a surface or travels maximum distance
3. **Surface Attachment**: On collision, hook stops movement, becomes kinematic, and notifies PlayerController of attachment point
4. **Rope Creation**: PlayerController creates DistanceJoint2D between player and hook, enabling rope physics
5. **Visual Rope**: LineRenderer updates each frame to show rope between player and hook positions
6. **Player Pull**: Unity's physics system handles realistic rope tension and player movement toward hook
7. **Hook Release**: Second mouse click destroys joint, hook GameObject, and hides rope visual

This system provides a solid foundation for a grappling hook mechanic that can be extended with additional features like rope swinging, hook cooldowns, or target-specific attachment points.