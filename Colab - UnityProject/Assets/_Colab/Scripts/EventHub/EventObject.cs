
public class EventObject
{
    public object eventObject;
    public object eventType;

    /*
    * Constructor
    * @param type further defines the Event type (Bsp. Übergeordnetes Event: Input, type: InputHorizontal)
    * @param obj the actual object send for the listening functions to process
    */
    public EventObject(object type, object obj)
    {
        this.eventObject = obj;
        this.eventType = type;
    }
    public EventObject(object type)
    {
        this.eventType = type;
    }

}
