using Finrix.Common.Definitions.Finance.Models;
using System;

namespace Finrix.Common.Definitions.Finance.GraphModel
{
    public class Node
    {
        public Asset Asset { get; set; }
        public decimal Quantity { get; set; }
        public Exchange? Exchange { get; set; }
        public Blockchain? Blockchain { get; set; }
        public Node(Asset asset, decimal quantity, Exchange? exchange = null, Blockchain? blockchain = null)
        {
            Asset = asset;
            Quantity = quantity;
            Exchange = exchange;
            Blockchain = blockchain;
        }



        public override bool Equals(object obj)
        {
            if (obj == null || GetType() != obj.GetType())
            {
                return false;
            }

            Node otherNode = (Node)obj;
            return Asset.Name == otherNode.Asset.Name && Exchange?.Name == otherNode.Exchange?.Name && Blockchain?.BlockchainName == otherNode.Blockchain?.BlockchainName;
        }

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 17;
                hash = hash * 23 + (Asset.Name?.GetHashCode() ?? 0);
                hash = hash * 23 + (Exchange?.Name?.GetHashCode() ?? Blockchain?.BlockchainName?.GetHashCode() ?? 0);
                return hash;
            }
            //return HashCode.Combine(Asset.Name, Exchange?.Name ?? Blockchain?.BlockchainName);
        }
        public override string ToString()
        {
            return $"Node: {Asset.Name} ({Exchange?.Name ?? Blockchain?.BlockchainName})";
        }
    }
}
