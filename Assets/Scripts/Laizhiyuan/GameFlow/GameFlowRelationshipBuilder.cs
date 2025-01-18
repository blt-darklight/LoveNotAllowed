using System;
using System.Collections.Generic;
/// <summary>
/// 游戏流程间流转关系构建类
/// </summary>
public abstract class GameFlowRelationshipBuilder
{
	private readonly Dictionary<Type, Dictionary<string, Type>> _gameFlowRelationship;
	private readonly GameFlowGroup _gameFlowGroup;
	public GameFlowRelationshipBuilder(GameFlowGroup gameFlowGroup) 
	{
		this._gameFlowGroup = gameFlowGroup;
		this._gameFlowRelationship = gameFlowGroup.gameFlowRelationship;
	}
	/// <summary>
	/// 开启一个构建
	/// </summary>
	/// <returns>构建完成的流程组</returns>
	public abstract GameFlowGroup Build();

	/// <summary>
	/// 开始一个构建
	/// </summary>
	/// <typeparam name="T">默认流程的类型</typeparam>
	/// <param name="name">流程组名称</param>
	protected GameFlowRelationshipBuilderHandler BegingBuild<T>(string name) where T : IGameFlowStage 
	{
		_gameFlowGroup.groupName = name;
		_gameFlowGroup.defaultGameFlow = typeof(T);
		return new GameFlowRelationshipBuilderHandler(_gameFlowGroup);
	}
	/// <summary>
	/// 游戏流程间流转关系构建类链式句柄
	/// </summary>
	public class GameFlowRelationshipBuilderHandler
	{
		private Type _current;
		private GameFlowGroup _gameFlowGroup;
		private IGameFlowSystem gameFlowSystem => GameFlowSystem.Instance;
		private readonly Dictionary<Type, Dictionary<string, Type>> _gameFlowRelationship;
		public GameFlowRelationshipBuilderHandler(GameFlowGroup gameFlowGroup) 
		{
			this._gameFlowGroup = gameFlowGroup;	
			this._gameFlowRelationship = gameFlowGroup.gameFlowRelationship;
			this._current = gameFlowGroup.defaultGameFlow;
			_gameFlowRelationship.Add(_current, new Dictionary<string, Type>());
			gameFlowSystem.allGameFlow[_current].gameFlowGroup = _gameFlowGroup;
		}
		/// <summary>
		/// 链接当前流程与目标流程
		/// </summary>
		/// <typeparam name="T">目标流程类型</typeparam>
		/// <param name="flowMark">目标流程的分支标识</param>
		public GameFlowRelationshipBuilderHandler Next<T>(string flowMark = "default") where T : IGameFlowStage
		{
			if (!_gameFlowRelationship[_current].ContainsKey(flowMark))
			{
				_gameFlowRelationship[_current].Add(flowMark, typeof(T));
				_current = typeof(T);
				if (!_gameFlowRelationship.ContainsKey(_current)) 
				{
					_gameFlowRelationship.Add(_current, new Dictionary<string, Type>());
					gameFlowSystem.allGameFlow[_current].gameFlowGroup = _gameFlowGroup;
				}
			}
			else 
			{
				throw new Exception($"GameFlow {_current.ToString()} aready has a next flow {typeof(T).ToString()} [flowMark:{flowMark}].");
			}
			return this;
		}
		/// <summary>
		/// 切换到已存在的流程作为当前流程
		/// </summary>
		public GameFlowRelationshipBuilderHandler Switch<T>() 
		{
			if (_gameFlowRelationship.ContainsKey(typeof(T)))
			{
				_current = typeof(T);
			}
			else 
			{
				throw new Exception($"GameFlow {typeof(T).ToString()} is not exist.");
			}
			return this;
		}
		/// <summary>
		/// 结束构建
		/// </summary>
		public GameFlowGroup EndBuild() 
		{
			return _gameFlowGroup;
		}
	}
}
