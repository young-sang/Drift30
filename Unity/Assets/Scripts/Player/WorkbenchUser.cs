using System;
using UnityEngine;
using UnityEngine.InputSystem;

// 제작대 곁에서 E로 제작대 창을 여닫는다 (세부 기획서 CRF-04).
// 창이 열려 있어도 시간이 흐르고 움직일 수 있다. 열린 제작대에서 멀어지거나 쓰러지면 저절로 닫힌다.
// Esc로 닫기는 Esc를 함께 쓰는 PauseMenuUI가 Close()를 불러 처리한다 (멈춤 메뉴보다 창 닫기가 먼저).
public class WorkbenchUser : MonoBehaviour
{
    [SerializeField] private CraftingConfig config;
    [SerializeField] private SurvivalStats stats;

    private Workbench nearest;
    private Workbench current;

    // 손 닿는 거리 안의 가장 가까운 제작대 ([E] 안내)
    public Workbench Nearest => nearest;
    public bool IsOpen => current != null;

    public event Action<Workbench> NearestChanged;
    public event Action<bool> OpenChanged;

    private void Update()
    {
        SetNearest(FindNearest());

        if (current != null && (!current.isActiveAndEnabled || stats.IsDead || !InReach(current)))
        {
            Close();
        }

        Keyboard keyboard = Keyboard.current;
        if (keyboard == null || !keyboard.eKey.wasPressedThisFrame || stats.IsDead)
        {
            return;
        }
        if (current != null)
        {
            Close();
        }
        else if (nearest != null)
        {
            current = nearest;
            OpenChanged?.Invoke(true);
        }
    }

    public void Close()
    {
        if (current == null)
        {
            return;
        }
        current = null;
        OpenChanged?.Invoke(false);
    }

    private Workbench FindNearest()
    {
        Workbench best = null;
        float bestDistance = float.MaxValue;
        foreach (Workbench bench in Workbench.Active)
        {
            float distance = FlatDistance(bench);
            if (distance <= config.WorkbenchReach && distance < bestDistance)
            {
                best = bench;
                bestDistance = distance;
            }
        }
        return best;
    }

    private bool InReach(Workbench bench)
    {
        return FlatDistance(bench) <= config.WorkbenchReach;
    }

    // 높이는 빼고 땅 위 거리만 잰다
    private float FlatDistance(Workbench bench)
    {
        Vector3 d = bench.transform.position - transform.position;
        d.y = 0f;
        return d.magnitude;
    }

    private void SetNearest(Workbench bench)
    {
        if (nearest == bench)
        {
            return;
        }
        nearest = bench;
        NearestChanged?.Invoke(bench);
    }

    private void OnDisable()
    {
        Close();
    }
}
