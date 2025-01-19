using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour ,IPlayer
{
    private Rigidbody2D rigidbody2D;
    private Animator animator;
    private int currentJumpCount;
    [SerializeField] private PlayerInputMapperSO inputMapper;
    [SerializeField] private PlayerDataSO playerDataTemplate;
    [SerializeField] private List<GameObject> spriteEffects = new List<GameObject>();
    private PlayerDataSO _playerData;

    private float AdditionalSpeed = 0;
    private float AdditionalSpeedFactor = 0.2f;

    public PlayerDataSO playerData => _playerData;
    public PlayerDataSO dataTemplate => playerDataTemplate;

    public CameraController cameraController
    {
        get{
            if(name == "Player01")
            {
                return GameObject.Find("Player01_Camera").GetComponent<CameraController>();
            }
            if(name == "Player02")
            {
                return GameObject.Find("Player02_Camera").GetComponent<CameraController>();
            }
            return null;
        }
    }

    // Start is called before the first frame update
    private float restartTimer = 0;
    void Start()
    {
        rigidbody2D = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        _playerData = ScriptableObject.CreateInstance<PlayerDataSO>();
        _playerData.CopyFrom(playerDataTemplate);
    }

    // Update is called once per frame
    void Update()
    {
        if(GameMain.gameEnd)
        {
            rigidbody2D.velocity = Vector2.zero;
            rigidbody2D.gravityScale = 0;
            return;
        }
        if(inputMapper == null) return;
        if(CheckInput(inputMapper.jumpKey) && currentJumpCount > 0 && !playerData.isStiff)
        {
            if(currentJumpCount != playerData.jumpCount)
            {
                rigidbody2D.velocity = new Vector2(rigidbody2D.velocity.x,0);
            }
            currentJumpCount--;
            rigidbody2D.AddForce(Vector2.up * playerData.jumpForce,ForceMode2D.Impulse);
            AudioManager.instance.Play("Jump");
        }
        else{
            if(CheckIsOnGround() && Mathf.Abs(rigidbody2D.velocity.y) < 0.01f){
                if(playerData.isRestart)
                {
                    playerData.isRestart = false;
                    playerData.isStiff = false;
                }
                currentJumpCount = playerData.jumpCount;
            }
        }
        //rigidbody2D.AddForce(Vector2.right * playerData.moveSpeed * Time.deltaTime,ForceMode2D.Force);
        //没触碰到墙壁就一直往前移动
        if(!CheckIsOnWall() && !playerData.isStiff)
        {
            transform.position += Vector3.right * (playerData.moveSpeed + AdditionalSpeed) * Time.deltaTime;
        }
        //低于死亡线位置 重置
        if(transform.position.y < PlayerDeadLine.YPos)
        {
            AudioManager.instance.Play("Lost");
            animator.SetTrigger("Flicker");
            playerData.isRestart = true;
            playerData.isStiff = true;
            transform.position = new Vector3(transform.position.x,CameraConstraint.YMax,0);
            rigidbody2D.velocity = Vector2.zero;
            rigidbody2D.gravityScale = 0;
        }
        if(playerData.isRestart)
        {
            restartTimer += Time.deltaTime;
            if(restartTimer > 0.5f)
            {
                playerData.isRestart = false;
                playerData.isStiff = false;
                restartTimer = 0f;
                rigidbody2D.gravityScale = 5;
                currentJumpCount = playerData.jumpCount;
            }
        }
        if(playerData.playerState != PlayerState.Normal)
        {
            if(playerData.playerState != PlayerState.SpeedDown){
                int index = (int)playerData.playerState;
                spriteEffects[index].SetActive(true);
            }
            else
            {
                animator.SetTrigger("SpeedDown");
            }
        }
        else
        {
            animator.SetTrigger("SpeedDownReset");
            for(int i = 0;i < spriteEffects.Count;i++)
            {
                spriteEffects[i].SetActive(false);
            }
        }
        Vector3 self = transform.position;
        Vector3 other = (this.GetAnotherPlayer() as PlayerController).transform.position;
        if(self.x < other.x)
        {
            AdditionalSpeed = Vector3.Distance(self,other) * AdditionalSpeedFactor;
            Mathf.Clamp(AdditionalSpeed,0,5);
        }
        else
        {
            Mathf.Lerp(AdditionalSpeed,0,Time.deltaTime);
        }
    }
    public void SetInputMapper(PlayerInputMapperSO inputMapper)
    {
        this.inputMapper = inputMapper;
    }
    public bool CheckIsOnGround()
    {
        RaycastHit2D hit2D = Physics2D.BoxCast(transform.position,new Vector2(0.5f,0.5f),0,Vector2.down,0.7f,LayerMask.GetMask("Ground"));
        return hit2D.collider != null;
    }
    public bool CheckIsOnWall(){
        RaycastHit2D hit2D = Physics2D.BoxCast(transform.position,new Vector2(0.5f,0.5f),0,Vector2.right,0.8f,LayerMask.GetMask("Ground"));
        return hit2D.collider!= null;
    }
    private bool CheckInput(KeyCode keyCode)=>Input.GetKeyDown(keyCode);

    private void OnTriggerEnter2D(Collider2D other) {
        //当触碰到场景道具的时候
        //根据传入的对象使用场景道具
        if(other.gameObject.layer == LayerMask.NameToLayer("SceneItem"))
        {
            ISceneItem sceneItem = other.gameObject.GetComponent<ISceneItem>();
            if(sceneItem != null)
            {
                if(sceneItem.effectSelf)
                    sceneItem.OnGet(this);
                else
                    //获取出自己之外的另一个玩家
                    sceneItem.OnGet(this.GetAnotherPlayer());
            }
        }


        Debug.Log("触碰tag"+ other.gameObject.tag);
        if (other.gameObject.tag == "Prop")
        {
            Destroy(other.gameObject);
        }
    }
    private void OnDrawGizmos() {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(transform.position,new Vector3(0.5f,0.5f,0));
        Gizmos.DrawWireCube(transform.position + Vector3.down * 0.7f,new Vector3(0.5f,0.5f,0));
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(transform.position,new Vector3(0.5f,0.5f,0));
        Gizmos.DrawWireCube(transform.position + Vector3.right * 0.8f,new Vector3(0.5f,0.5f,0));
    }
}

public static class PlayerControllerExtension
{
    public static IPlayer GetAnotherPlayer(this IPlayer player)
    {
        if((player as PlayerController).gameObject.name == "Player02")
        {
            return GameObject.Find("Player01").GetComponent<IPlayer>();
        }
        else
        {
            return GameObject.Find("Player02").GetComponent<IPlayer>();
        }
    }
}

public enum PlayerState 
{
    SpeedUp = 0,
    Stiff,
    Invincible,
    Normal,
    SpeedDown
}