using System.Collections.Generic;
using EventDelegate = System.Action<object>;
using System;
public class EventHub
{

    private static EventHub _Instance;


    Dictionary<int, List<EventDelegate>> ObjectSpecificEvents = new Dictionary<int, List<EventDelegate>>();

    private List<EventDelegate> GlobalEvents = new List<EventDelegate>();

    public static EventHub Instance
    {
        get
        {

            if (_Instance == null)
            {
                _Instance = new EventHub();
                _Instance.Initialize();
            }
            return _Instance;
        }
    }
    
    void Initialize()
    {
        for (int i = 0; i < Enum.GetValues(typeof(EGlobalEvent)).Length; i++)
        {
            GlobalEvents.Add(null);
        }
    }

    /**
 * Subscribe to the given event
 * @param id The event to subscribe to
 * @param callback The function to call when this event is being executed
 */
    public void SubscribeGlobalEvent(EGlobalEvent id, EventDelegate callback)
    {
        if(!GlobalEvents.Contains(callback))
        {
            GlobalEvents[(int)id] += callback;
        }
    }

    public void SubscribeObjectSpecificEvent(ELocalEvent id, EventDelegate callback, int objectID)
    {
        if(ObjectSpecificEvents.ContainsKey(objectID))
        {
            ObjectSpecificEvents[objectID][(int)id] += callback;
        }
        else
        {
            List<EventDelegate> newList = new List<EventDelegate>();
            for (int i = 0; i < Enum.GetValues(typeof(ELocalEvent)).Length; i++)
            {
                newList.Add(null);
            }
            newList[(int)id] += callback;
            ObjectSpecificEvents.Add(objectID, newList);
        }
    }

    /**
 * Unsubscribe from an event
 * @param id The event to unsubscribe from
 * @oaram callback The function to be removed from the delegate
 */
    public  void UnsubscribeGlobalEvent(EGlobalEvent id, EventDelegate callback)
    {
            GlobalEvents[(int)id] -= callback;
    }
    public void UnsubscribeObjectSpecificEvent(ELocalEvent id, EventDelegate callback, int objectID)
    {
        if(ObjectSpecificEvents.ContainsKey(objectID))
        {
            ObjectSpecificEvents[objectID][(int)id] -= callback;
        }
    }

    /**
 * Dispatches the specified event
 * @param id The event enum specified in the EEvent enum to execute
 * @param args The object of arguments to send to the event
 */
    public void DispatchGlobalEvent(EGlobalEvent id, object args)
    {
        // Make sure the instance exists and at least one event of type id has been subscribed to
        GlobalEvents[(int)id]?.Invoke(args);
    }
    public void DispatchObjectSpecificEvent(ELocalEvent id, object args, int objectID)
    {
        if(ObjectSpecificEvents.ContainsKey(objectID))
        {
            if (ObjectSpecificEvents[objectID][(int)id] != null)
                ObjectSpecificEvents[objectID][(int)id](args);
        }
    }
}




