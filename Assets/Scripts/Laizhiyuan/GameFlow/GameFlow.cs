/// <summary>
/// 单个游戏流程接口
/// </summary>
public interface IGameFlowStage{
	public GameFlowGroup gameFlowGroup { get; set; }
	public void GameFlowEnter();
	public void GameFlowUpdate();
	public void GameFlowExit();
	public void EnterNext(string flowMark);
}
public abstract class AbstractGameFlowStage : IGameFlowStage
{
	private GameFlowGroup _gameFlowGroup;
	public GameFlowGroup gameFlowGroup 
	{
		get => _gameFlowGroup;
		set => _gameFlowGroup = value;
	}

	protected virtual void OnFlowEnter() { }
	public void GameFlowEnter()
	{
		OnFlowEnter();
	}
	protected virtual void OnFlowExit() { }
	public void GameFlowExit()
	{
		OnFlowExit();
	}
	protected virtual void OnFlowUpdate() { }
	public void GameFlowUpdate()
	{
		OnFlowUpdate();
	}
	/// <summary>
	/// 进入所在流程组流转关系的下一个流程
	/// </summary>
	public void EnterNext(string flowMark = "default") 
	{
		gameFlowGroup?.EnterNext(flowMark);
	}
	/// <summary>
	/// 关闭当前流程组
	/// </summary>
	public void EndFlow() => gameFlowGroup?.EndFlow();
}
