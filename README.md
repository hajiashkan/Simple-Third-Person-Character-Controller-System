# Third Person Character Controller

A third person character controller system

I start this project to practise :
- OOP structure
- SOLID principles
- MVP architecture
- Clean code
- Unit Testing

## Technologies
- Unity
- C#
- MVP Architecture
- SOLID Principle
- NUnit


## Features
- Character movement
- Character rotate
- Camera follow
- Camera rotate
- Walk / Run system
- Input system
- Unit testing

## Architecture
this project follow MVP architecture

Installer
↓
View
↓
Presenter
↓
Services
↓
Model

- Installer handle the hole dependencies between layers
- View is the only part in these layer which is Monobehavier and in scene
- Presenter handle the main logic and apply the changes
- Services is where the actual action happen
- Model cantain the data which Services layer use

## Project Structure

Assets
|
|—Scripts
|  |—Character
|  |  |—Installer
|  |  |—Interface
|  |  |—Model
|  |  |—Presenter
|  |  |—Services
|  |  |—View
|  |
|  |—Cursor
|  |  |—View
|  |
|  |—Shared
|  |  |—Exeption Handling
|  |  |—Utilities
|
|—Tests

## Installation

1. Clone the Project
2. Open in Unity
3. Open the sample scene
4. Press play

## Test

This project use playmode testing and implement NUnit for:
- FilterRotationService
- RotationService
- TransportationService

## Athure

Ashkan Haji

Unity developer
