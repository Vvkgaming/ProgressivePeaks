
/*
 * Vivek Sharma
 * Game Developer
 * Dec 2022
 */
public class RLog_Manager
{
    public CSVReader_Random csvPb;
    private int _dataIndex = -1;
    private int _roundIndex = -1;

    public RLog_Manager()
    {
        csvPb = new CSVReader_Random();
    }

    public GameSession CurrentSession
    {
        get { return csvPb.data[_dataIndex]; }
    }

    public Round CurrentRound
    {
        get { return csvPb.data[_dataIndex].rounds[_roundIndex]; }
    }

    public Round PreviousRound
    {
        get { return csvPb.data[_dataIndex].rounds[_roundIndex - 1]; }
    }

    public Round NextRound
    {
        get { return csvPb.data[_dataIndex].rounds[_roundIndex - 1]; }
    }

    public int CurrentSessionIndex
    {
        get { return _dataIndex; }
    }

    public int CurrentRoundIndex
    {
        get { return _roundIndex; }
    }


    public void OnNextSessionStart()
    {
        _dataIndex = 87;// ++;
        _roundIndex = 0;
    }
    //For Non Tumbling Game call this method in first line inside GenerateSpinResponse
    //For Tumbling Call this method inside While of Do of tmubler
    public void OnNextRoundStart()
    {
        _roundIndex++;
    }





}
