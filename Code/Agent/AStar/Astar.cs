using System.Collections.Generic;
using UnityEngine;

public class AstarNode
{
    public bool canPass;
    public AstarNode parentNode;
    public Vector2Int position;
    public int F => G + H;
    public int G;
    public int H;

    public AstarNode(Vector2Int position)
    {
        // this.canPass = canPass;
        this.position = position;
    }
}

public class Astar : MonoBehaviour
{
    public Vector2Int FindPath(Vector2 firstPos, Vector2 targetPos, LayerMask layerMask){
        AstarNode startNode = new AstarNode(Vector2Int.RoundToInt(firstPos));
        AstarNode endNode = new AstarNode(Vector2Int.RoundToInt(targetPos));
        AstarNode currentNode;
        List<Vector2Int> pathList = new();
        List<AstarNode> openList = new();
        List<AstarNode> closeList = new();
        // if(Physics2D.Raycast(startPos.position, Vector2.zero, 0.1f).collider != null)    

        openList.Add(startNode);
        currentNode = startNode;
        int x = 0;
        while(openList.Count > 0){//마지막 위치가 도착지점이 될때까지 실행
            currentNode = openList[0];
            foreach(AstarNode node in openList){
                if(currentNode.F >= node.F && currentNode.H > node.H)
                    currentNode = node;
            }
            openList.Remove(currentNode);
            closeList.Add(currentNode);

            AddOpenList(currentNode, currentNode.position + new Vector2Int(0, 1), endNode, ref openList, closeList, layerMask);
            AddOpenList(currentNode, currentNode.position + new Vector2Int(0, -1), endNode, ref openList, closeList, layerMask);
            AddOpenList(currentNode, currentNode.position + new Vector2Int(1, 0), endNode, ref openList, closeList, layerMask);
            AddOpenList(currentNode, currentNode.position + new Vector2Int(-1, 0), endNode, ref openList, closeList, layerMask);

            if(currentNode.position == endNode.position) break;

            x++;
            if(x>650){
                Debug.LogError("Astar : 오류 발생 (650회 이상 반복됨) ");
                return Vector2Int.zero;
            } 
        }

        AstarNode endCurNode = currentNode;
        while(endCurNode.parentNode != null) {
            pathList.Add(endCurNode.position);
            endCurNode = endCurNode.parentNode;
        }
        //path.Add(startNode.position);
        pathList.Reverse();
        
        /*//테스트
        for (int i = 0; i < path.Count; i++)
        {
            Debug.DrawRay(new Vector3(path[i].x, path[i].y, 0) , new Vector2((path[i + 1] - path[i]).x, (path[i + 1] - path[i]).y), Color.red);
        }*/
        Vector2Int path = pathList[0];
        
        return path;
    }
    
    static ref List<AstarNode> AddOpenList(AstarNode currentNode, Vector2Int checkPos, AstarNode endNode, ref List<AstarNode> openList, List<AstarNode> closeList, LayerMask layerMask){
        AstarNode newNode = new AstarNode(checkPos);
        if(Physics2D.Raycast(checkPos, Vector2.zero, 0.1f, layerMask).collider == null)
            if(closeList.Find(node => node.position == checkPos) == null && openList.Find(node => node.position == checkPos) == null)
            {
                int G = currentNode.G + 1;
                int H = Mathf.Abs(endNode.position.x - checkPos.x) + Mathf.Abs(endNode.position.y - checkPos.y);
                newNode.G = G;
                newNode.H = H;
                newNode.parentNode = currentNode;
                openList.Add(newNode);
            }
        return ref openList;
    }
}