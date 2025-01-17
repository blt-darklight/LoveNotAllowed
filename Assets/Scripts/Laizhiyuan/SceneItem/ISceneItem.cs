using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 场景道具接口
/// </summary>
public interface ISceneItem
{
    /// <summary>
    /// 是否对自己生效 false为对对方生效
    /// </summary>
    bool effectSelf { get; }
    /// <summary>
    /// 触碰道具使用的具体逻辑
    /// </summary>
    void OnGet(IPlayer player);
}