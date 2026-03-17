namespace WorkSpace.Domain.Dtos;

public class ActionService<T>
{
    public bool Success { get; set; }      
    public string Message { get; set; }=string.Empty;     
    public T? Data { get; set; }            
}
