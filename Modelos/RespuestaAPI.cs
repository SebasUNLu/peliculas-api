using System.Net;


namespace API_Curso.VSCode.webapi.Modelos
{
  public class RespuestaAPI
  {
    public RespuestaAPI()
    {
      ErrorMessage = new List<string>();
    }

    public HttpStatusCode StatusCode { get; set; }
    public bool IsSuccess { get; set; } = true;
    public List<string> ErrorMessage { get; set; }
    public object Result { get; set; }
  }
}