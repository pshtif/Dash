/*
 *	Created by:  Peter @sHTiF Stefcek
 */

using System;
using System.Collections.Generic;

namespace Dash
{
    public class NodeFlowData : IAttributeDataCollection
    {
        public int inputIndex = 0;

        // Identity of the execution this flow belongs to. Propagated by Clone() so every hop and
        // fan-out sibling shares it. Null until a flow origin (or the NodeBase.Execute safety net)
        // assigns one. Runtime-only; never serialized into a graph asset.
        public GraphExecution execution;

        // Per-node error state of ONE run through ONE node. The flow data handed to a node body is
        // that node's private clone, so these mark "this run of this node errored" without touching
        // concurrent flows on the same node. Deliberately not copied by Clone(): the next node
        // starts clean. Used only when errors do not cancel the flow (see NodeBase.SetError).
        [NonSerialized]
        internal bool nodeErrored;

        [NonSerialized]
        internal bool nodeFrameClosed;

        protected Dictionary<string, object> _attributes;

        public NodeFlowData(Dictionary<string, object> p_properties = null)
        {
            _attributes = p_properties == null
                ? new Dictionary<string, object>()
                : new Dictionary<string, object>(p_properties);
        }

        public bool HasAttribute(string p_name)
        {
            return _attributes.ContainsKey(p_name);
        }

        public Type GetAttributeType(string p_name)
        {
            if (HasAttribute(p_name))
            {
                return _attributes[p_name].GetType();
            }

            return null;
        }

        public void RemoveAttribute(string p_name)
        {
            _attributes.Remove(p_name);
        }

        public T GetAttribute<T>(string p_name)
        {
            return (T)_attributes[p_name];
        }

        public object GetAttribute(string p_name)
        {
            return _attributes[p_name];
        }
        
        public void SetAttribute(string p_name, object p_value)
        {
            if (_attributes.ContainsKey(p_name))
            {
                _attributes[p_name] = p_value;
            }
            else
            {
                _attributes.Add(p_name, p_value);
            }
        }

        public void SetAttribute<T>(string p_name, T p_value)
        {
            if (_attributes.ContainsKey(p_name))
            {
                _attributes[p_name] = p_value;
            }
            else
            {
                _attributes.Add(p_name, p_value);
            }
        }

        public NodeFlowData Clone()
        {
            var ndf = new NodeFlowData(_attributes);
            ndf.inputIndex = inputIndex;
            ndf.execution = execution;
            return ndf;
        } 
        
        public Dictionary<string, object>.Enumerator GetEnumerator()
        {
            return _attributes.GetEnumerator();
        }

        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return ((System.Collections.IEnumerable)_attributes.Values).GetEnumerator();
        }
    }
    
    // TODO implement pooling
}