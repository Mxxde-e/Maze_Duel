CRYPT DECORATION ASSETS

CryptProps.png: AI-generated decorative crate, barrel, and rock-pile artwork, generated for this project using OpenAI image generation. Sliced into three sprites by the Unity Sprite Editor Data Provider API.
CryptLit.mat / CryptTorchLighting.shader: visual-only world-space amber torch lighting. CryptAtmosphere supplies up to 16 torch positions; the shader provides soft falloff and subtle flicker. This does not add damage, collisions, or gameplay hazards.
CryptTorch.cs cycles the existing Lowbit Lab torch sprite frames. Those frames and floor-detail tiles retain the license in Assets/Art/Dungeon/LowbitLab-LICENSE.txt.

Scene objects: Decorations/Props and Decorations/Torches; FloorDetails under the maze Grid. Added props and floor details have no colliders. Original maze floor and wall tiles are unchanged.
