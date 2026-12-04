# ScriptableObject Event System for Unity

A decoupled event architecture for Unity using ScriptableObjects. This system allows different game systems and components to communicate without maintaining direct references to one another.

It also includes a built-in Event Debugger to monitor event activity during runtime, making it easier to understand, trace, and maintain communication across your project.

## Features

- **Decoupled Communication:** GameObjects communicate through ScriptableObject events instead of direct references.
- **Event Listeners:** Components can subscribe to multiple events and define their own responses through UnityEvents.
- **Generic Events:** Support for events that carry data, allowing systems to exchange information.
- **Centralized Event Utility:** A single utility class handles event invocation and reference validation.
- **Runtime Event Debugger:** Monitor events as they are raised during gameplay.
- **Invocation Tracking:** Identify which GameObject and component triggered an event.
- **Event Information:** View the event name, sender, scene, frame number, timestamp, and event value.
- **Object Navigation:** Select and locate the GameObject responsible for raising an event directly from the debugger.
- **Log Management:** Clear event history or pause logging whenever needed.

---

## How It Works

The system is built around three main elements:

### 1. GameEvent (ScriptableObject)

A GameEvent is an event asset that acts as a communication channel between different systems.

When an event is raised, it notifies every component currently registered as a listener.

Because events are ScriptableObjects, multiple objects can reference the same event asset without needing direct references to each other.

### 2. GameEventListener

The GameEventListener component is responsible for subscribing to events and executing responses.

Each listener can subscribe to multiple GameEvents, with a separate UnityEvent response for each one.

Listeners automatically register when enabled and unregister when disabled.

This allows responses to be configured directly through the Inspector without requiring additional code.

### 3. GameEventUtility

GameEventUtility provides a centralized way to raise events.

Instead of invoking events directly, components use the utility method to raise them.

It also checks for missing event references and provides warnings when an event has not been assigned.

The utility additionally integrates with the Event Debugger, recording information about each invocation.

---

## Usage

### Creating an Event

1. Right-click inside the Project window.
2. Navigate to `SOEvents`.
3. Create a GameEvent.
4. Give it a descriptive name.

For example:

- PlayerDied
- PlayerJumped
- EnemyDefeated
- LevelCompleted
- AllowPlayerMovement
- DisallowPlayerMovement

### Raising an Event

To raise an event, use GameEventUtility:

```csharp
GameEventUtility.Raise(disallowPlayerMovement, this);
```

The utility automatically retrieves the event's name from its ScriptableObject asset.

The `this` parameter identifies the component responsible for raising the event, allowing the debugger to track its source.

### Listening to an Event

1. Add the GameEventListener component to a GameObject.
2. Add an element to its Event Responses array.
3. Assign the desired GameEvent.
4. Configure the response through the UnityEvent Inspector.

Whenever the assigned event is raised, the corresponding response will execute.

### Generic Events

The system also supports generic events that can pass data between components.

For example, an event can carry an integer, float, string, or another supported data type.

Use the generic GameEventUtility overload to raise these events:

```csharp
GameEventUtility.Raise(
    playerHealthChanged,
    currentHealth,
    this
);
```

This allows listeners to receive information without requiring direct communication between the sender and receiver.

---

## Event Debugger

The system includes a custom EditorWindow for monitoring event activity during Play Mode.

Open it through:

`Tools → Game Events → Debug Window`


<h2>Debugger Features</h2>

<table>
<tr>
<td width="60%" valign="top">

<h3>Enable Event Debugging</h3>
Enables or disables event logging globally. When enabled, events raised through GameEventUtility are recorded in the debugger.

<h3>Pause Logging</h3>
Temporarily stops recording new events without disabling the debugger.

<h3>Event History</h3>
Displays a chronological list of raised events, with the newest events appearing first.

Each entry contains:
- Event name
- Invoking GameObject
- Invoking component
- Scene name
- Frame number
- Timestamp
- Event value, if applicable

<h3>Select Invoker</h3>
Allows you to select and ping the GameObject responsible for raising an event directly from its log entry.

<h3>Clear Logs</h3>
Clears the current event history.

</td>
<td width="40%" valign="top" align="center">
<img src="https://github.com/user-attachments/assets/d6cb6eb6-4111-43cb-b3af-c5b0620ee914" width="100%" alt="Game Event Debugger"/>
</td>
</tr>
</table>

<p>
The debugger is particularly useful when tracking down unexpected interactions between systems or understanding the sequence of events during gameplay.
</p>


## Example

Consider a player health system.

When the player's health reaches zero, the PlayerHealth component raises a PlayerDied event:

```csharp
GameEventUtility.Raise(playerDied, this);
```

Several independent systems can listen to this event:

- GameManager displays the game-over state.
- AudioManager plays the death sound.
- UIManager displays the death screen.
- CameraController triggers a death camera effect.

None of these systems need to reference each other.

They only need a reference to the same GameEvent asset.

This keeps systems independent while allowing them to react to the same gameplay events.

---

## Design Philosophy

The main goal of this architecture is to reduce dependencies between gameplay systems while keeping communication easy to understand and maintain.

ScriptableObject events provide the communication layer, GameEventListener handles subscriptions and responses, and GameEventUtility centralizes event invocation.

The main criticism in the SOAP system is that once you start adding lots of SOevents, things get quickly out of hands, as you can't accurately locate what invokes what.
Which is the primary reason I created the Debugger, to be able to pinpoint exactly what invokes each event.

The Event Debugger adds visibility to the architecture by showing which components are triggering events and when they occur.

The result is a flexible event-driven architecture that can grow alongside a Unity project without requiring every system to know about the others.
