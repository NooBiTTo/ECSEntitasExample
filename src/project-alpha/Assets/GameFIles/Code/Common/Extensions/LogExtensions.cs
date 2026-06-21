namespace GameFiles.Code.Common.Extensions
{
    public static class LogExtensions
    {
        public static string Name(this GameEntity entity)
        {
            var name = "";
            if (entity.hasName)
            {
                name += entity.Name;
            }else
            {
                name += "no_name";
            }
            
            if (entity.hasId)
            {
                name += $"#{entity.Id}";
            }

            return name;
        }
    }
}