using AI;
using DependencyInjection;
using UnityEngine;

// https://github.com/adammyhre/Unity-Dependency-Injection-Lite

// https://github.com/adammyhre/Unity-Service-Locator

public class GoapFactory : MonoBehaviour, IDependencyProvider
{
    private void Awake()
    {
        //ServiceLocator.Global.Register(this);
    }

    [Provide]
    public GoapFactory ProvideFactory()
    {
        return this;
    }

    public IGoapPlanner CreatePlanner()
    {
        return new GoapPlanner();
    }
}