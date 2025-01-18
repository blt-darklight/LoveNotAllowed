using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class SceneAreaBase : MonoBehaviour, ISceneArea
{
    protected virtual void EnterArea(IPlayer player){}
    public void OnEnter(IPlayer player)
    {
        EnterArea(player);
    }

    protected virtual void ExitArea(IPlayer player){}
    public void OnExit(IPlayer player)
    {
        ExitArea(player);
    }

    protected virtual void StayArea(IPlayer player){}
    public void OnStay(IPlayer player)
    {
        StayArea(player);
    }

    private void OnTriggerEnter2D(Collider2D other) {
        if(other.TryGetComponent(out IPlayer player)){
            OnEnter(player);
        }
    }

    private void OnTriggerExit2D(Collider2D other) {
        if(other.TryGetComponent(out IPlayer player)){
            OnExit(player);
        }
    }

    private void OnTriggerStay2D(Collider2D other) {
        if(other.TryGetComponent(out IPlayer player)){
            OnStay(player);
        }
    }

}
