

namespace MathSim23
{
    public class ClusterAdditionalWildsRandomLogs : RandomLogManager
    {
        private ClusterAdditionalWildsDI dep;
        public ClusterAdditionalWildsRandomLogs(ClusterAdditionalWildsDI dep) : base(dep)
        {
            this.dep = dep;
        }
    }
}
