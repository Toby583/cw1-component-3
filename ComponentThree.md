**COMPONENT THREE - MOVING PLATFORM**

Creator: Toby Edney

**Overview**

This component provides you with a moving platform that bounces between two points, and allows a player to stand ontop.

## How It Works

The component uses two scripts: `MovingPlatform, ParentPlayer`.

``MovingPlatform`` - This code works simply by using transform.translate to move the platform with whatever speed you wish, where an if statement checks if the platform hits an object with tag point, if yes then negative the 
speed to move the platform in the opposite direction.

``ParentPlayer`` - This code simply works by a trigger event that detects if the player interacts with an object with tag Platform, if yes then parent the player to the platform so it moves with it, else parent the player
to the world.

## Setup & Usage

**The component contains two scripts, a platform, a temporary player object, two points, and two temporary materials**

**The MovingPlatform script contains 2 variables:**
``speed`` - What speed you wish the platform to move!
``platform`` - Your platform object

- From the package, drag PlatformParent into the hierarchy, making sure both Point A & B have tags of "Point".
- If you are not using the platform within the package, make sure to drag it into the MovingPlatform's script "Platform" slot.
- Drag the player object into the scene, or if you are using your own player object, drag ParentPlayer into it, make sure the object has a collider and a rigidbody, with Freeze Rotations set on X,Y,Z.

## Design Decisions & Reflection

When making this component I wanted to keep it simple and easy to implement into your game, and now reflecting on the process it took to make it, I strongly believe I achieved a component that is simple and easy to use.

## Extending the component

This component can be extended by making the platform move with a button, have a delay before moving to the next point, and so on.

## Example of what this code achieves

This component achieves a simple to use game mechanic that provides a developer with moving platforms they can add to their game! An example where it could be used is for a level involving parkour or puzzles, where
you need to use the moving platform to get to another section.
