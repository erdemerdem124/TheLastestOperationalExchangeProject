using System;

namespace Finrix.Common.Definitions.Finance.GraphModel
{
    public class Edge
    {
        public GraphActionType? TypeAction { get; set; }
        public Func<decimal, decimal> TransformationFunction { get; set; }
        public TimeSpan? AvgTimeDuration { get; set; }
        public decimal? CostsFees { get; set; }

        public Node StartNode { get; set; }
        public Node EndNode { get; set; }

        public Pair? CorrespondingPair { get; set; }

        public Edge(Node startNode, Node endNode, GraphActionType? typeAction, Func<decimal, decimal> transformationFunction = null, TimeSpan? avgTimeDuration = null, decimal? costsFees = null, Pair correspondingPair = null)
        {
            StartNode = startNode;
            EndNode = endNode;
            TypeAction = typeAction;
            TransformationFunction = transformationFunction;
            AvgTimeDuration = avgTimeDuration;
            CostsFees = costsFees;
            CorrespondingPair = correspondingPair;
        }

        public decimal SimulateOutput(decimal input)
        {
            if (TransformationFunction != null)
            {
                return TransformationFunction(input);
            }
            throw new InvalidOperationException("Transformation function is not set.");
        }

        public override string ToString()
        {
            return $"Edge: {TypeAction} from {StartNode} to {EndNode} {CorrespondingPair}";
        }
    }
}
