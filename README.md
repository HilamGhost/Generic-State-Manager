# 🧠 StateManager<T>

A **generic state machine system** for Unity.  
Because `if (isJumping)` and `else if (isWalking)` spaghetti deserves to stay in the kitchen. 🍝  

---

## 📖 Overview
`StateManager<T>` is a simple finite state machine where:  
- `T` is your MonoBehaviour (the thing being managed).  
- Each state inherits from `State<T>` and knows how to behave.  
- Switching states is as easy as calling `ChangeState<YourState>()`.  

No more 400-line Update() methods. 🎉  

---

## ⚙️ Features
- 🎬 **ChangeState<U>()**: Swap between states like Netflix binging.  
- 🔄 **IsState<U>()**: Check what state you’re in.  
- 🧹 **ClearStates()**: Yeet all states into the void.  
- 🔔 Supports `Update`, `FixedUpdate`, `LateUpdate`, collisions, and triggers — all neatly delegated to the current state.  

---

## 🛠️ Usage
```csharp
public class Player : MonoBehaviour
{
    private StateManager<Player> _stateManager;

    void Awake()
    {
        _stateManager = new StateManager<Player>(this);
        _stateManager.ChangeState<IdleState>();
    }

    void Update()
    {
        _stateManager.OnStateUpdate();
    }
}
