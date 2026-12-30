using UnityEngine;
using System.Collections.Generic;
using System.Collections;

/// <summary>
/// Provides Screen utilities
/// </summary>
public class screenUtils
{
    #region Feilds
    static int screen_width;
    static int screen_height;
    static float screen_left;
    static float screen_right;
    static float screen_top;
    static float screen_bottom;

    public static float ScreenLeft
    {
        get
        {
            CheckScreenSizeChanged();
            return screen_left;
        }
    }
    public static float ScreenRight
    {
        get
        {
            CheckScreenSizeChanged();
            return screen_right;
        }
    }
    public static float ScreenTop
    {
        get
        {
            CheckScreenSizeChanged();
            return screen_top;
        }
    }
    public static float ScreenBottom
    {
        get
        {
            CheckScreenSizeChanged();
            return screen_bottom;
        }
    }



    #endregion

    #region Methods

    private static void CheckScreenSizeChanged()
    {
        if(screen_height != Screen.height || screen_width != Screen.width)
        {
            Initialize();
        }
    }

    public static void Initialize()
    {
        screen_width = Screen.width;
        screen_height = Screen.height;

        float screen_z = -Camera.main.transform.position.z;
        Vector3 lower_left_screen_coord = new Vector3(0, 0, screen_z);
        Vector3 upper_right_screen_coord = new Vector3(screen_width, screen_height, screen_z);

        Vector3 lower_left_world = Camera.main.ScreenToWorldPoint(lower_left_screen_coord);
        Vector3 upper_right_world = Camera.main.ScreenToWorldPoint(upper_right_screen_coord);

        screen_left = lower_left_world.x;
        screen_right = upper_right_world.x;
        screen_bottom = lower_left_world.y;
        screen_top = upper_right_world.y;
    }

    static float clampf(float value, float min, float max)
    {
        if (value < min)
        {
            value = min;
        }
        else if (value > max)
        {
            value = max;
        }
        return value;
    }

    public static Vector2 in_screen_pos(Vector2 pos,float vert_offset = 0,float hor_offset = 0)
    {
        pos.y = clampf(
            pos.y,
            ScreenBottom + vert_offset,
            ScreenTop - vert_offset
            );
        pos.x = clampf(
            pos.x,
            ScreenLeft + hor_offset,
            ScreenRight - hor_offset
            );
        return pos;
    }


    #endregion


}
