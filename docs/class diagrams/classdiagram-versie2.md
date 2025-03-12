``` Mermaid 
classDiagram
direction TB
    class Scene {
	    coins Coin[]
	    hearts Heart[]
	    player Player
    }

    class Coin {
	    position: Vector2
	    sprite: Sprite
    }

    class Heart {
	    position: Vector2
	    sprite: Sprite
    }

    class Player {
	    position: Vector2
	    sprite: Sprite
    }

    class Enemy {
	    position: Vector2
	    sprite: Sprite
    }

    class PlayerMovement {
	    movementSpeed: number
	    jumpForce: number
	    jumps: number
	    HandleMovement()
	    HandleInput()
	    ApplyMovement()
	    Jump()
	    Walk()
    }

    class PlayerHealth {
	    maxHealth: number
	    currentHealth: number
	    UpdateHearts()
	    TakeDamage()
    }

    class CoinManager {
	    coinCounter: number
	    pickUpSystem: PickUpSystem
	    AddCount()
	    GetCurrentCount()
    }

    class PickUpSystem {
	    pickUpEvent: Event Action
	    colliderObject: Collider2D
	    OntriggerEnter2D()
    }

    class HealthManager {
	    playerHealth: PlayerHealth
	    pickUpSystem: PickUpSystem
	    AddHealth()
    }

    class EnemyMovement {
	    movementSpeed: number
	    jumpForce: number
	    DefaultMovement()
	    DetectObstacle()
	    HandleObstacle()
	    Jump()
	    Walk()
    }

    class Checkpoint {
	    position: Vector2
	    sprite: Sprite
    }

    Scene <|-- Coin
    Scene <|-- Heart
    Scene <|-- Player
    Scene <|-- Enemy
    Player <|-- PlayerMovement
    Player <|-- PlayerHealth
    Coin <|-- CoinManager
    Coin <|-- PickUpSystem
    Heart <|-- PickUpSystem
    Heart <|-- HealthManager
    Enemy <|-- EnemyMovement
    Scene <|-- Checkpoint
    PlayerHealth -- HealthManager
```

## Unity Datatypes

###  Vector2
Een datatype dat een 2D-coördinaat (x, y) vertegenwoordigt. Het wordt gebruikt voor posities, bewegingen en berekeningen in een 2D-ruimte.
Bron: [Unity documentatie Vector2](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/Vector2.html)

### Sprite
Een 2D-afbeelding die wordt gebruikt voor personages, objecten en achtergronden in een 2D-spel.
Bron: [Unity documentatie Sprite2](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/Sprite.html)