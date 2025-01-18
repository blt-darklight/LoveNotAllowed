using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 场景区域 如加速减速等等
/// </summary>
public interface ISceneArea
{
    /// <summary>
    /// 进入该区域 
    /// </summary>
    void OnEnter(IPlayer player);
    /// <summary>
    /// 在区域内时
    /// </summary>
    void OnStay(IPlayer player);
    /// <summary>
    /// 离开区域
    /// </summary>
    void OnExit(IPlayer player);
}
