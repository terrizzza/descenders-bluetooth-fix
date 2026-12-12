// Diagnostic only: logs input state whenever it changes. Called once per frame.
using System;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.EventSystems;
using InControl;

public static class DescProbe
{
    static string _last = "";
    static string _path;
    static bool _dead;

    public static void Tick()
    {
        if (_dead) return;
        try
        {
            if (_path == null)
            {
                _path = Path.Combine(Application.persistentDataPath, "input_probe.log");
                File.WriteAllText(_path, "probe start\r\n");
            }

            var sb = new StringBuilder();
            var active = InControl.InputManager.ActiveDevice;
            sb.Append("active=").Append(Describe(active));

            var devices = InControl.InputManager.Devices;
            sb.Append(" devices=[");
            for (int i = 0; i < devices.Count; i++)
                sb.Append(Describe(devices[i])).Append(devices[i].IsUnknown ? "(unknown)" : "(known)").Append(";");
            sb.Append("]");

            if (active != null)
                sb.Append(" A=").Append(active.Action1.IsPressed)
                  .Append(" B=").Append(active.Action2.IsPressed)
                  .Append(" Cmd=").Append(active.Command.IsPressed)
                  .Append(" dirX=").Append(Bucket(active.Direction.X))
                  .Append(" dirY=").Append(Bucket(active.Direction.Y));

            var es = EventSystem.current;
            if (es == null) sb.Append(" es=null");
            else
            {
                var sel = es.currentSelectedGameObject;
                sb.Append(" nav=").Append(es.sendNavigationEvents)
                  .Append(" sel=").Append(sel == null ? "null" : sel.name + (sel.activeInHierarchy ? "" : "(inactive)"));
                var cur = es.currentInputModule;
                sb.Append(" module=").Append(cur == null ? "null" : cur.GetType().Name);
                var m = es.GetComponent<InControlInputModule>();
                if (m != null)
                {
                    sb.Append(" mEnabled=").Append(m.enabled);
                    if (m.SubmitAction != null) sb.Append(" submit=").Append(m.SubmitAction.IsPressed);
                    if (m.CancelAction != null) sb.Append(" cancel=").Append(m.CancelAction.IsPressed);
                    if (m.MoveAction != null) sb.Append(" moveX=").Append(Bucket(m.MoveAction.X)).Append(" moveY=").Append(Bucket(m.MoveAction.Y));
                }
            }
            sb.Append(" focus=").Append(Application.isFocused);

            var line = sb.ToString();
            if (line != _last)
            {
                _last = line;
                File.AppendAllText(_path, Time.realtimeSinceStartup.ToString("F3") + " ts=" + Time.timeScale.ToString("F2") + " " + line + "\r\n");
            }
        }
        catch (Exception e)
        {
            _dead = true;
            try { File.AppendAllText(_path ?? "input_probe.err", "probe error: " + e + "\r\n"); } catch { }
        }
    }

    static string Describe(InputDevice d)
    {
        return d == null ? "null" : d.GetType().Name + ":" + d.Name;
    }

    static string Bucket(float v)
    {
        return v > 0.5f ? "+" : v < -0.5f ? "-" : "0";
    }
}
