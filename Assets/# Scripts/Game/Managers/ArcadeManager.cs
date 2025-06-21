
using Core;
using Infrastructure;
using R3;
using UnityEngine;
using Zenject;

public class ArcadeManager : ManagerBase
{
    public ReactiveProperty<Arcade> ActiveArcade { get; private set; } = new ReactiveProperty<Arcade>();

    public void SetActiveArcade(Arcade arcade)
    {
        ActiveArcade.Value = arcade;
    }

    public override void Startup()
    {

    }
}
