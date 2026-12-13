using System.Collections;
using System.Collections.Generic;
using UnityEngine;



/*
 * If P hides in the forest, fill Stealth points
 * If P hides in location without enemies, gain 3 Stealth points
 * if P hides in location with enemies, gain 1
 */
public class player_hide : auto_exit_state
{
    public override string called_next_state => "player_choose";

    public override string state_name => "player_hide";

    public override bool loc_click_sub => false;

    public override void loc_click(Location loc)
    {
        throw new System.NotImplementedException();
    }

    protected override void state_work()
    {
        ap_process(1);

    }

    protected override void ap_act()
    {
        base.ap_act();

        Player p = man.player;
        Location l = p.current_location;

        if (l is Forest)
        {
            p.stealth_sys.fill_stealth_points();
        }
        else if (l.get_enemies().Count > 0) // if it's not a forest, it must be a clearing
        {
            p.stealth_sys.update_stealth(1);
        }
        else
        {
            p.stealth_sys.update_stealth(3);
        }
    }


}
