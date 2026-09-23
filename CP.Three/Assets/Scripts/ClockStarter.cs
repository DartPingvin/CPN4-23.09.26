using Unity.VisualScripting;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ClockStarter : MonoBehaviour
{
    [SerializeField] private Button clockstart;
    [SerializeField] private Image clock;
    [SerializeField] private float timercount;
    [SerializeField] private TextMeshProUGUI counttext;
    [SerializeField] private Image line;
    [SerializeField] private float linetime;
    [SerializeField] private TextMeshProUGUI gold;
    private float _timer;
    private float _limer;
    private int _count;
    private int _gold;
    void Awake()
    {
        UpdateUI();
        clockstart.onClick.AddListener(GoldChecer);
    }
    private void RadialClock()
    {
        _timer = timercount;
        _count++;
        UpdateUI();
    }
    private void Update()
    {
        RadialTimer();
        LineTimer();
        UpdateUI();
    }
    private void RadialTimer()
    {
        if (_timer > 0)
        {
            _timer -= Time.deltaTime;
            clock.fillAmount = _timer / timercount;
        }
        else if (_timer <= 0)
        {
            _timer = 0;
        }
    }
    private void GoldChecer()
    {
        if (_gold >= 5&& _timer == 0)
        {
            _gold -= 5;
            RadialClock();
        }
    }
    private void LineTimer()
    {
        if (_limer>0)
        {
            _limer -= Time.deltaTime;
            line.fillAmount = 1-_limer / linetime;
        }
        else
        {
            _gold++;
            _limer = linetime;
        }
    }
    private void UpdateUI()
    {
        counttext.text = $"Button was pressed {_count.ToString()} times!";
        gold.text = $"You have {_gold.ToString()} gold!";
    }
}
