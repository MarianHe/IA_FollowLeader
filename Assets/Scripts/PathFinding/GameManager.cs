using System;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class GameManager : MonoBehaviour
{
    [Header("Layer Masks")]
    [SerializeField] LayerMask _obstacleMask;
    [SerializeField] LayerMask _wallsMask;

    [Header("Dictionary")]
    public Dictionary<string, List<Pf_Node>> calculatedPaths = new Dictionary<string, List<Pf_Node>>();

    [Header("Lists")]
    public List<Pf_Node> nodesList = new List<Pf_Node>();
    public List<Agent> blueTeamList = new List<Agent>();
    public List<Agent> greenTeamList = new List<Agent>();

    [Header("References")]
    private PF _pf = default;
    [SerializeField] public Leader _greenLeader1;
    [SerializeField] public Leader _blueLeader2;
    [SerializeField] TextMeshProUGUI _winTxt;
    [SerializeField] Canvas _winCanvas;
    [SerializeField] Image _winImage;

    public static GameManager instance = default;

    public Action<List<Pf_Node>> targetNodeEvent;

    private void Awake()
    {
        if (!instance) instance = this;
        else Destroy(gameObject);

        _winCanvas.enabled = false;
        Time.timeScale = 1f;

        _pf = new();
    }

    void Update()
    {
        CheckGameState();

        if (Input.GetMouseButtonDown(1) && _greenLeader1.fsm.currentState != _greenLeader1.escapeState)
        {
            SelectNode(Color.green, _greenLeader1);
            NotifyPath(TeamType.green);
        }

        if (Input.GetMouseButtonDown(0) && _blueLeader2.fsm.currentState != _blueLeader2.escapeState)
        {
            SelectNode(Color.blue, _blueLeader2);
            NotifyPath(TeamType.blue);
        }

        if (Input.GetKeyDown(KeyCode.Return))
        {

            if (_greenLeader1.leaderMovement._path != null && _greenLeader1.fsm.currentState != _greenLeader1.escapeState)
            {
                _greenLeader1.fsm.SendInput(Leader.Input_FollowPath);
            }

            if (_blueLeader2.leaderMovement._path != null && _blueLeader2.fsm.currentState != _blueLeader2.escapeState)
            {
                _blueLeader2.fsm.SendInput(Leader.Input_FollowPath);
            }
        }

    }

    public void UpdateTeams()
    {
        foreach (var member in blueTeamList)
        {
            member._enemyTeamList = greenTeamList;
        }

        foreach (var member in greenTeamList)
        {
            member._enemyTeamList = blueTeamList;
        }
    }

    public void ContructPath(Pf_Node targetNode, AgentMovement agentMovement)
    {
        string agentKey = agentMovement._agent.name;

        if (calculatedPaths.ContainsKey(agentKey))
        {
            ClearPath(agentMovement._agent);

            List<Pf_Node> path = _pf.CosntructThetaStar(agentMovement.FindClosestNode(), targetNode, _obstacleMask);

            if (path != null)
            {
                calculatedPaths[agentKey] = path;
                agentMovement.SetPath(path);
                PaintPath(path);
            }
            else
            {
                Debug.LogWarning($"No valid path found for {agentKey}.");
            }
        }
        else
        {
            List<Pf_Node> path = _pf.CosntructThetaStar(agentMovement.FindClosestNode(), targetNode, _obstacleMask);

            if (path != null)
            {
                calculatedPaths[agentKey] = path;
                agentMovement.SetPath(path);
                PaintPath(path);
            }
            else
            {
                Debug.LogWarning($"No valid path found for {agentKey}.");
            }
        }
    }

    public void ClearPath(Agent agent)
    {
        string agentKey = agent.name;

        if (calculatedPaths.ContainsKey(agentKey))
        {
            ResetPaintPath(nodesList);
            calculatedPaths.Remove(agentKey);
            agent._path.Clear();
        }
    }

    public void PaintPath(List<Pf_Node> path)
    {
        int index = 1;
        foreach (var item in path)
        {
            PaintGameObject(item.gameObject, Color.Lerp(Color.red, Color.yellow, index / path.Count));
            index++;
        }
    }

    public void ResetPaintPath(List<Pf_Node> path)
    {
        foreach (var item in path)
        {
            PaintGameObject(item.gameObject, Color.white);
        }
    }

    public void PaintGameObject(GameObject obj, Color color)
    {
        obj.GetComponent<Renderer>().material.color = color;
    }

    void SelectNode(Color colorTargetNode, Leader leader)
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            Vector3 clickPosition = hit.point;
            Pf_Node closestNode = null;
            float closestDistance = float.MaxValue;

            foreach (Pf_Node node in nodesList)
            {
                float distance = Vector3.Distance(clickPosition, node.transform.position);
                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closestNode = node;                   
                }
            }

            if (closestNode != null)
            {
                if (leader == _greenLeader1)
                {
                    _greenLeader1.goalNode = closestNode;
                }
                else
                {
                    _blueLeader2.goalNode = closestNode;
                }

                ContructPath(closestNode, leader.leaderMovement);

                Renderer nodeRenderer = closestNode.GetComponent<Renderer>();
                if (nodeRenderer != null)
                {
                    nodeRenderer.material.color = colorTargetNode;
                }
            }
        }
    }

    void NotifyPath(TeamType team)
    {
        if (team == TeamType.blue)
        {
            if (_blueLeader2.leaderMovement._path != null && _blueLeader2.fsm.currentState != _blueLeader2.escapeState)
            {
                _blueLeader2.fsm.SendInput(Leader.Input_FollowPath);
            }

            foreach (var follower in blueTeamList)
            {
                follower.fsm.SendInput(Followers.Input_FollowLeader);
            }
        }
        else
        {
            if (_greenLeader1.leaderMovement._path != null && _greenLeader1.fsm.currentState != _greenLeader1.escapeState)
            {
                _greenLeader1.fsm.SendInput(Leader.Input_FollowPath);
            }

            foreach (var follower in greenTeamList)
            {
                follower.fsm.SendInput(Followers.Input_FollowLeader);
            }
        }
    }

    void CheckGameState()
    {
        if (_blueLeader2.life <= 0 )
        {
            _winCanvas.enabled = true;
            _winTxt.text = "GREEN TEAM WIN";
            _winImage.color = Color.green;
            Time.timeScale = 0f;
        }

        if(_greenLeader1.life <= 0)
        {
            _winCanvas.enabled = true;
            _winTxt.text = "BLUE TEAM WIN";
            _winImage.color = Color.blue;
            Time.timeScale = 0f;
        }
    }

    public void RestarGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
