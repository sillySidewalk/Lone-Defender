using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class player_turn : game_state
{
    public override string game_state_name { get; } = nameof(player_turn);
    public Player player; // The current Player pawn selected, mostly used by states

    public override void start_state()
    {
        man.request_change_state(nameof(player_start_state));
    }

    public override void end_state()
    {
        
    }

    public override void init()
    {
        //Debug.LogWarning("player_turn init() needs to be implemented");
    }

    public override string get_next()
    {
        string current_state = man.current_state.state_name;

        if (current_state == nameof(player_start_state))
        {
            return nameof(player_choose);
        }
        else if(current_state == nameof(player_choose))
        {
            return nameof(LD_event_state);
        }
        else if(current_state == nameof(player_hide))
        {
            return nameof(player_choose);
        }
        else if (current_state == nameof(player_choose))
        {
            return nameof(player_end_turn);
        }
        else if(current_state == nameof(player_healing))
        {
            return nameof(player_choose);
        }
        else if (current_state == nameof(LD_event_state))
        {
            return nameof(player_end_turn);
            
        }

        return null;
    }
}
