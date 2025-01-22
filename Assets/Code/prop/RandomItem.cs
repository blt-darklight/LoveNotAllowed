using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RandomItem : MonoBehaviour, ISceneItem
{
	private bool isOnGet = false;
	public bool effectSelf => true;
	private GameObject _targetItem;

	public List<GameObject> sceneItems = new List<GameObject>();

	public void OnGet(IPlayer player)
	{
		isOnGet = true;
		GameObject item = Instantiate(_targetItem);
		item.transform.position = Vector3.down * 100;
		ISceneItem sceneItem = item.GetComponent<ISceneItem>();
		if (sceneItem.effectSelf)
		{
			sceneItem.OnGet(player);
		}
		else 
		{
			sceneItem.OnGet(Random.value > 0.5f?player : player.GetAnotherPlayer());
		}
		Destroy(gameObject);
	}

	private void Update()
	{
		if (isOnGet) return;
		_targetItem = sceneItems[Random.Range(0,sceneItems.Count)];
	}
}
