# Entity Anatomy: `UltimateHypno` (Charmatron)

* **Plant Index (`TravelUnlocks`):** `9`
* **Travel Mode Modifiers:** Weak `UltiBuff` = `18` | Strong `UltiBuff` = `19`
* **Inheritance Chain:** `Plant` $\rightarrow$ `Shooter` $\rightarrow$ `UltimateHypno`
* **Sub-Species Inheritance:** `UltimateHypnoPumpkin` inherits Modifiers `18` and `19` via `MixData.BaseOfUltimatePlants`.

---

## 1. Decompiled Class Signature (`Assembly-CSharp.dll`)

```csharp
namespace Il2Cpp
{
    public class UltimateHypno : Shooter
    {
        // Child game objects representing physical magnet attachments
        public GameObject mag1; // Level 1 magnet/bucket attachment
        public GameObject mag2; // Level 2 magnet/bucket attachment
        public GameObject mag3; // Level 3 magnet/bucket attachment (Modifier 19 exclusive)

        // Item consumption entry point
        public virtual bool UseItem(BucketType bucketType, Bucket bucket);

        // Core execution routines
        protected virtual Bullet Shoot1();
        protected virtual void PlantShootUpdate();
        protected virtual void AttributeEvent();
    }
}
```

---

## 2. Full Charge Determination Logic

```csharp
// Evaluate saturation state considering active modifiers
bool isFull = cachedHasStrongMod
    ? (hypno.mag3 != null && hypno.mag3.activeInHierarchy)
    : ((hypno.mag2 != null && hypno.mag2.activeInHierarchy) ||
       (hypno.mag3 != null && hypno.mag3.activeInHierarchy));

if (!isFull)
{
    // Plant requires additional charging resources
}
```

---

Back: [Ultimate Plant Anatomy Index](README.md) | [03. Ultimate Plant Series & Modifier System](../03-ultimate-plants-and-modifiers.md)
