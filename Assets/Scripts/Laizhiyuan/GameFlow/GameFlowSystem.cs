using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HalfDog.GameMonoUpdater;
using UnityEngine; 
public interface IGameFlowSystem
{
	/// <summary>
	/// 所有的游戏流程
	/// </summary>
	public Dictionary<Type, IGameFlowStage> allGameFlow { get; }
	/// <summary>
	/// 开启一个流程
	/// </summary>
	public void StartGameFlow(string flowGroupName);
	/// <summary>
	/// 获取到对应的流程组
	/// </summary>
	public GameFlowGroup GetGameFlowGroup(string groupName);
}
/// <summary>
/// 游戏流程系统 负责控制游戏流程
/// </summary>
public class GameFlowSystem : MonoBehaviour, IGameFlowSystem
{
	private static GameFlowSystem _instance;

	public static GameFlowSystem Instance
	{
		get
		{
			if (_instance == null)
			{
				var obj = new GameObject("GameFlowSystem");
				_instance = obj.AddComponent<GameFlowSystem>();
			}
			return _instance;
		}
	}
	private Dictionary<Type,IGameFlowStage> _allGameFlows = new Dictionary<Type,IGameFlowStage>();
	private Dictionary<string, GameFlowGroup> _allGameFlowGroups = new Dictionary<string, GameFlowGroup>();
	private GameFlowGroup[] gameFlowGroups;
	public Dictionary<Type, IGameFlowStage> allGameFlow => _allGameFlows;
	private void Awake() {
		_instance = this;
		DontDestroyOnLoad(gameObject);
	}
	private void Start() {
		//在这里加载所有的流程并存储
		Assembly assembly = typeof(GameFlowSystem).Assembly;
		List<Type> gFlows = assembly.GetExportedTypes().Where(type => typeof(IGameFlowStage).IsAssignableFrom(type) && !type.IsAbstract).ToList();
		for (int i = 0; i < gFlows.Count; i++)
		{
			IGameFlowStage gameFlow = Activator.CreateInstance(gFlows[i]) as IGameFlowStage;
			_allGameFlows.Add(gFlows[i],gameFlow);
		}
		//加载所有的流程后加载流程关系构建器构建流程间的关系
		List<Type> flowBuilders = assembly.GetExportedTypes().Where(type => type.IsSubclassOf(typeof(GameFlowRelationshipBuilder)) && !type.IsAbstract).ToList();
		for (int i = 0; i < flowBuilders.Count; i++)
		{
			//创建一个游戏流程组并初始化
			GameFlowGroup gameFlowGroup = new GameFlowGroup(_allGameFlows);
			//实例化一个游戏流程流转关系构建类
			GameFlowRelationshipBuilder Builder = Activator.CreateInstance(flowBuilders[i], gameFlowGroup) as GameFlowRelationshipBuilder;
			//开启构建
			gameFlowGroup = Builder.Build();
			_allGameFlowGroups.Add(gameFlowGroup.groupName,gameFlowGroup);
		}
		gameFlowGroups = _allGameFlowGroups.Values.ToArray();
	}

	public void StartGameFlow(string flowGroupName)
	{
		var group = GetGameFlowGroup(flowGroupName);
		if (group != null) 
		{
			group.BegingFlow();
			return;
		}
		Debug.LogWarning($"没有称作{flowGroupName}的流程组");
	}

	public GameFlowGroup GetGameFlowGroup(string groupName) 
	{
		if (!_allGameFlowGroups.ContainsKey(groupName)) return null;
		return _allGameFlowGroups[groupName];
	}

	private void Update() {
		for (int i = 0; i < gameFlowGroups.Length; i++)
		{
			gameFlowGroups[i].currentGameFlow?.GameFlowUpdate();
		}
	}
}
