# Signals

Signals is a lightweight signal and event dispatch library for Unity 2022.3 LTS.

## Installation

In Unity Package Manager, choose **Add package from git URL** and enter this versioned URL.

```text
https://github.com/mice/app-signals.git#v1.0.1
```

The UPM package ID is `com.app.signals` and the runtime assembly is `Signals`.

## Basic Usage

```csharp
using System;
using SignalsLib;
using UnityEngine;

Action<int> listener = value => Debug.Log(value);
SignalsEventUtils.AddListener("score", listener);
SignalsEventUtils.Dispatch("score", 42);
SignalsEventUtils.RemoveListener(listener);
```

Use the same generic payload types when registering listeners, dispatching events, and removing keyed listeners.

## License

MIT. [License text](LICENSE)
