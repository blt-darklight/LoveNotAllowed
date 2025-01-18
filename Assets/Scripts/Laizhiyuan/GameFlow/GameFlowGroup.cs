using System;
using System.Collections.Generic;
using UnityEngine;
 
/// <summary>
/// 游戏流程组 管理存储一组成关系的流程
/// </summary>
public class GameFlowGroup
{
	//所有的流程
	private readonly Dictionary<Type, IGameFlowStage> _allGameFlows;
	//当前组中的流程间关系
	private Dictionary<Type, Dictionary<string, Type>> _gameFlowRelationship = new Dictionary<Type, Dictionary<string, Type>>();
	//当前处在的流程类型
	private Type _currentGameFlow;
	private bool _isBegin;
	private bool _isFinished;
	/// <summary>
	/// 流程组名称 唯一
	/// </summary>
	public string groupName;
	/// <summary>
	/// 默认的流程 开启一个流程的起点
	/// </summary>
	public Type defaultGameFlow;
	/// <summary>
	/// 游戏流程间的流转关系
	/// </summary>
	public Dictionary<Type, Dictionary<string, Type>> gameFlowRelationship => _gameFlowRelationship;
	/// <summary>
	/// 当前处在的流程的实例
	/// </summary>
	public IGameFlowStage currentGameFlow => (_currentGameFlow != null && _allGameFlows.ContainsKey(_currentGameFlow)) ? _allGameFlows[_currentGameFlow] : null;
	/// <summary>
	/// 流程是否开启
	/// </summary>
	public bool isBegin => _isBegin;
	/// <summary>
	/// 流程是否结束
	/// </summary>
	public bool finishedGameFlow => _isFinished;

	public GameFlowGroup(Dictionary<Type, IGameFlowStage> allGameFlows) 
	{
		_allGameFlows = allGameFlows;
	}
	/// <summary>
	/// 进入下一个流程
	/// </summary>
	/// <param name="flowMark">流程标识 用于区分不同的流程分支</param>
	public void EnterNext(string flowMark = "default")
	{
		if (_currentGameFlow == null) 
		{
			Debug.LogWarning("please call BegingFlow() before EnterNext()");
			return;
		}
		//当前流程没有任何关联
		if (!_gameFlowRelationship.ContainsKey(_currentGameFlow))
		{
			throw new Exception($"{_currentGameFlow.Name} has not any relationship.");
		}
		//当前没有指定的关联
		if (flowMark != "default" && !_gameFlowRelationship[_currentGameFlow].ContainsKey(flowMark))
		{
			if (_gameFlowRelationship[_currentGameFlow].ContainsKey("default"))
			{
				flowMark = "default";
			}
			//也没有默认的关联 则退出
			else
			{
				Debug.Log($"{_currentGameFlow.Name} has not any relationship called {flowMark}.");
				return;
			}
		}
		//进入到下一个流程
		currentGameFlow?.GameFlowExit();
		_currentGameFlow = _gameFlowRelationship[_currentGameFlow][flowMark];
		currentGameFlow.GameFlowEnter();
	}

	/// <summary>
	/// 去到指定的流程
	/// </summary>
	public void Goto<T>(Action beforFlowEnter = null) where T : IGameFlowStage 
	{
		if (_currentGameFlow == null)
		{
			Debug.LogWarning("please call BegingFlow() before EnterNext()");
			return;
		}
		if (_allGameFlows.ContainsKey(typeof(T))) 
		{
			currentGameFlow?.GameFlowExit();
			_currentGameFlow = typeof(T);
			beforFlowEnter?.Invoke();
			currentGameFlow.GameFlowEnter();
		}
	}

	/// <summary>
	/// 开启流程
	/// </summary>
	public void BegingFlow() 
	{
		_isBegin = true;
		_currentGameFlow = defaultGameFlow;
		currentGameFlow.GameFlowEnter();
	}
	/// <summary>
	/// 结束流程
	/// </summary>
	public void EndFlow() 
	{
		_isBegin = false;
		currentGameFlow?.GameFlowExit();
		_currentGameFlow = null;
	}
}
