namespace Phocus.Helpers.Interfaces
{
    public interface IObjectValidationHelper
    {
        public ObjectValidationResult ValidateObject<T>(T obj);
    }
}
