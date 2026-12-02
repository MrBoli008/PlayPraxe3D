using System.Collections.Generic;
using UnityEngine;

public interface IDamageable
{
    void TakeDamage(float amount, Vector3 hitOrigin, GameObject source);
}

public static class AnimatorSafe
{
    private static readonly Dictionary<RuntimeAnimatorController, HashSet<string>> cache =
        new Dictionary<RuntimeAnimatorController, HashSet<string>>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetCache()
    {
        cache.Clear();
    }

    public static bool Has(Animator animator, string name, AnimatorControllerParameterType type)
    {
        if (animator == null || animator.runtimeAnimatorController == null || !animator.isActiveAndEnabled)
            return false;

        RuntimeAnimatorController controller = animator.runtimeAnimatorController;
        if (!cache.TryGetValue(controller, out HashSet<string> known))
        {
            known = new HashSet<string>();
            foreach (AnimatorControllerParameter p in animator.parameters)
                known.Add(p.type + ":" + p.name);
            cache[controller] = known;
        }
        return known.Contains(type + ":" + name);
    }

    public static void Trigger(Animator animator, string name)
    {
        if (Has(animator, name, AnimatorControllerParameterType.Trigger)) animator.SetTrigger(name);
    }

    public static void Float(Animator animator, string name, float value)
    {
        if (Has(animator, name, AnimatorControllerParameterType.Float)) animator.SetFloat(name, value);
    }

    public static void Bool(Animator animator, string name, bool value)
    {
        if (Has(animator, name, AnimatorControllerParameterType.Bool)) animator.SetBool(name, value);
    }
}
