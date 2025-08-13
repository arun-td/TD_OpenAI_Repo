using Microsoft.SemanticKernel.Agents;
using Microsoft.SemanticKernel;

namespace NL2SQL.Service.Agents
{
    public abstract class BaseAgent
    {
        protected abstract string Name();
        protected abstract string Instructions();
        protected abstract Kernel Kernel();
        protected abstract KernelArguments Arguments();

        public ChatCompletionAgent Create()
        {
            return new ChatCompletionAgent
            {
                Name = Name(),
                Instructions = Instructions(),
                Kernel = Kernel(),
                Arguments = Arguments()
            };
        }
    }
}
