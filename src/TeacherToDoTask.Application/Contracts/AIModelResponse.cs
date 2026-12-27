namespace TeacherToDoTask.Application.Contracts
{
    public class AIModelResponse
    {
        public string Output { get; private set; }

        public string ModelName { get; private set; }

        public AIModelResponse(
            string output,
            string modelName)
        {
            Output = output;
            ModelName = modelName;
        }
    }
}