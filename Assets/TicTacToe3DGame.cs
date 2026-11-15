using UnityEngine;
using UnityEngine.InputSystem;

public class TicTacToe3DGame : MonoBehaviour
{
    private GameObject[,] cells = new GameObject[3, 3];
    private GameObject[,] placedMarks = new GameObject[3, 3];
    private GameObject board;
    private string[,] marks = new string[3, 3];
    private string currentPlayer = "X";
    private string message = "X's turn";
    private bool gameOver;
    private bool matchOver;
    private int xWins;
    private int oWins;
    private int draws;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void StartGame()
    {
        new GameObject("Tic-Tac-Toe Game").AddComponent<TicTacToe3DGame>();
    }

    private void Start()
    {
        Camera camera = Camera.main;
        if (camera == null)
            camera = new GameObject("Main Camera").AddComponent<Camera>();

        camera.tag = "MainCamera";
        camera.transform.position = new Vector3(0, 8, -9);
        camera.transform.LookAt(Vector3.zero);
        camera.orthographic = false;
        camera.fieldOfView = 42;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.12f, 0.15f, 0.2f);

        CreateBoard();
    }

    private void CreateBoard()
    {
        Material cellMaterial = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        cellMaterial.color = new Color(0.28f, 0.36f, 0.48f);

        if (board == null)
        {
            board = GameObject.CreatePrimitive(PrimitiveType.Cube);
            board.name = "Raised Board";
            board.transform.position = new Vector3(0, -0.28f, 0);
            board.transform.localScale = new Vector3(6.1f, 0.45f, 6.1f);
            Material boardMaterial = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            boardMaterial.color = new Color(0.12f, 0.17f, 0.24f);
            board.GetComponent<Renderer>().sharedMaterial = boardMaterial;
        }

        for (int row = 0; row < 3; row++)
        {
            for (int column = 0; column < 3; column++)
            {
                GameObject cell = GameObject.CreatePrimitive(PrimitiveType.Cube);
                cell.name = "Cell " + row + ", " + column;
                cell.transform.position = new Vector3((column - 1) * 1.9f, 0, (1 - row) * 1.9f);
                cell.transform.localScale = new Vector3(1.75f, 0.25f, 1.75f);
                cell.GetComponent<Renderer>().sharedMaterial = cellMaterial;
                cells[row, column] = cell;
            }
        }
    }

    private void Update()
    {
        if (gameOver || Mouse.current == null || !Mouse.current.leftButton.wasPressedThisFrame)
            return;

        Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
        if (!Physics.Raycast(ray, out RaycastHit hit))
            return;

        for (int row = 0; row < 3; row++)
        {
            for (int column = 0; column < 3; column++)
            {
                if (hit.collider.gameObject == cells[row, column] && marks[row, column] == null)
                {
                    PlaceMark(row, column);
                    return;
                }
            }
        }
    }

    private void PlaceMark(int row, int column)
    {
        marks[row, column] = currentPlayer;

        GameObject mark = new GameObject(currentPlayer);
        placedMarks[row, column] = mark;
        mark.transform.position = cells[row, column].transform.position + new Vector3(0, 0.24f, 0);

        Material pieceMaterial = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        pieceMaterial.color = currentPlayer == "X" ? new Color(1f, 0.58f, 0.16f) : new Color(0.2f, 0.75f, 1f);

        if (currentPlayer == "X")
        {
            GameObject firstLine = GameObject.CreatePrimitive(PrimitiveType.Cube);
            firstLine.transform.SetParent(mark.transform);
            firstLine.transform.localPosition = Vector3.zero;
            firstLine.transform.localRotation = Quaternion.Euler(0, 45, 0);
            firstLine.transform.localScale = new Vector3(1.15f, 0.16f, 0.18f);
            firstLine.GetComponent<Renderer>().sharedMaterial = pieceMaterial;

            GameObject secondLine = GameObject.CreatePrimitive(PrimitiveType.Cube);
            secondLine.transform.SetParent(mark.transform);
            secondLine.transform.localPosition = Vector3.zero;
            secondLine.transform.localRotation = Quaternion.Euler(0, -45, 0);
            secondLine.transform.localScale = new Vector3(1.15f, 0.16f, 0.18f);
            secondLine.GetComponent<Renderer>().sharedMaterial = pieceMaterial;
        }
        else
        {
            for (int part = 0; part < 12; part++)
            {
                float angle = part * Mathf.PI * 2 / 12;
                GameObject ringPart = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                ringPart.transform.SetParent(mark.transform);
                ringPart.transform.localPosition = new Vector3(Mathf.Cos(angle) * 0.42f, 0, Mathf.Sin(angle) * 0.42f);
                ringPart.transform.localScale = new Vector3(0.28f, 0.18f, 0.28f);
                ringPart.GetComponent<Renderer>().sharedMaterial = pieceMaterial;
            }
        }

        if (HasWon())
        {
            if (currentPlayer == "X")
                xWins++;
            else
                oWins++;

            gameOver = true;
            if (xWins == 3 || oWins == 3)
            {
                message = currentPlayer + " wins the match!";
                matchOver = true;
            }
            else
            {
                message = currentPlayer + " wins this round!";
            }
        }
        else if (BoardIsFull())
        {
            draws++;
            message = "It's a draw!";
            gameOver = true;
        }
        else
        {
            currentPlayer = currentPlayer == "X" ? "O" : "X";
            message = currentPlayer + "'s turn";
        }
    }

    private bool HasWon()
    {
        for (int i = 0; i < 3; i++)
        {
            if (marks[i, 0] == currentPlayer && marks[i, 1] == currentPlayer && marks[i, 2] == currentPlayer)
                return true;
            if (marks[0, i] == currentPlayer && marks[1, i] == currentPlayer && marks[2, i] == currentPlayer)
                return true;
        }

        return (marks[0, 0] == currentPlayer && marks[1, 1] == currentPlayer && marks[2, 2] == currentPlayer)
            || (marks[0, 2] == currentPlayer && marks[1, 1] == currentPlayer && marks[2, 0] == currentPlayer);
    }

    private bool BoardIsFull()
    {
        for (int row = 0; row < 3; row++)
            for (int column = 0; column < 3; column++)
                if (marks[row, column] == null)
                    return false;

        return true;
    }

    private void OnGUI()
    {
        float scorePanelX = Screen.width / 2 - 135;
        GUI.Box(new Rect(scorePanelX, 42, 270, 112), message + " | First to 3");
        GUI.Label(new Rect(scorePanelX + 18, 72, 240, 24), "X  Wins: " + xWins + "   Losses: " + oWins);
        GUI.Label(new Rect(scorePanelX + 18, 96, 240, 24), "O  Wins: " + oWins + "   Losses: " + xWins);
        GUI.Label(new Rect(scorePanelX + 18, 120, 240, 24), "Draws: " + draws);

        if (matchOver)
        {
            if (GUI.Button(new Rect(Screen.width / 2 - 75, Screen.height - 65, 150, 42), "New Match"))
            {
                xWins = 0;
                oWins = 0;
                draws = 0;
                matchOver = false;
                RestartRound();
            }
        }
        else if (gameOver)
        {
            if (GUI.Button(new Rect(Screen.width / 2 - 75, Screen.height - 65, 150, 42), "Next Round"))
                RestartRound();
        }
        else if (GUI.Button(new Rect(Screen.width / 2 - 75, Screen.height - 65, 150, 42), "Restart Round"))
        {
            RestartRound();
        }
    }

    private void RestartRound()
    {
        for (int row = 0; row < 3; row++)
            for (int column = 0; column < 3; column++)
            {
                Destroy(cells[row, column]);
                if (placedMarks[row, column] != null)
                    Destroy(placedMarks[row, column]);
            }

        cells = new GameObject[3, 3];
        placedMarks = new GameObject[3, 3];
        marks = new string[3, 3];
        currentPlayer = "X";
        message = "X's turn";
        gameOver = false;
        CreateBoard();
    }
}
