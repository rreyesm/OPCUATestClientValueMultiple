using Opc.Ua;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace OPCUATestClientValueMultiple.Classes
{

    internal class NodeList
    {
        internal List<NodeModel> NodeModels { get; set; }
        internal NodeList()
        {
            NodeModels = new List<NodeModel>();
        }

        internal void AddNodeVariable(string variableOPCUATogether)
        {
            if (variableOPCUATogether.Contains(';'))
            {
                variableOPCUATogether = variableOPCUATogether.Replace(" ", "");
                string pattern1 = "\\s*=\\s*";
                string pattern2 = "\\s*;\\s*";
                variableOPCUATogether = Regex.Replace(variableOPCUATogether, pattern1, "=");
                variableOPCUATogether = Regex.Replace(variableOPCUATogether, pattern2, ";");

                string[] temp = variableOPCUATogether.Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
                if (temp != null && temp.Length == 2)
                {
                    NodeModel nodeModel = new NodeModel
                    {
                        VariableTogether = variableOPCUATogether,
                        NameSpace = temp[0],
                        StringVarieble = temp[1]
                    };
                    NodeModels.Add(nodeModel);

                }
            }
        }

        internal void AddNodeListVariable(List<string> variablesList)
        {
            foreach (var variableOPCUATogether in variablesList)
            {
                if (variableOPCUATogether.Contains(';'))
                {
                    var variableTemp = variableOPCUATogether;

                    string pattern1 = "\\s*=\\s*";
                    string pattern2 = "\\s*;\\s*";
                    variableTemp = Regex.Replace(variableTemp, pattern1, "=");
                    variableTemp = Regex.Replace(variableTemp, pattern2, ";");

                    string[] temp = variableTemp.Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
                    if (temp != null && temp.Length == 2)
                    {
                        NodeModel nodeModel = new NodeModel
                        {
                            VariableTogether = variableTemp,
                            NameSpace = temp[0],
                            StringVarieble = temp[1]
                        };
                        NodeModels.Add(nodeModel);

                    }
                }
            }

        }

        internal List<ReadValueId> GetNodeList()
        {
            List<ReadValueId> list = new List<ReadValueId>();

            foreach (var item in NodeModels)
            {
                ReadValueId readValueId = new ReadValueId();
                readValueId.NodeId = item.VariableTogether;
                readValueId.AttributeId = Attributes.Value;
                list.Add(readValueId);

            }

            return list;
        }

        internal List<DataValueExt> GetRelations(ReadValueId[] nodesToRead2, DataValueCollection dataValues2)
        {
            List<DataValueExt> list = new List<DataValueExt>();
            for (int i = 0; i < nodesToRead2.Length - 1; i++)
            {
                list.Add(new DataValueExt(
                    nodesToRead2[i].NodeId.ToString(),
                    dataValues2[i].Value,
                    dataValues2[i].StatusCode
                ));
            }

            return list;
        }
    }
}
