export const ConvertingJsonToRequiredFormat = (node) => {
  let processedNode = { data: {} };
  // Data
  const keys = Object.keys(node).filter((key) => key !== "inverseParent");
  keys.forEach((key) => {
    processedNode.data[key] = node[key];
  });
  // Children
  if (node.inverseParent != null && node.inverseParent.length > 0) {
    processedNode.children = [];
    for (let i = 0; i < node.inverseParent.length; i++) {
      processedNode.children.push(
        ConvertingJsonToRequiredFormat(node.inverseParent[i])
      );
      if (
        node.inverseParent[i].globalMessages !== undefined &&
        node.inverseParent[i].globalMessages.length > 0
      ) {
        for (let j = 0; j < node.inverseParent[i].globalMessages.length; j++) {
          processedNode.children.push(
            ConvertingJsonToRequiredFormat(
              node.inverseParent[i].globalMessages[j]
            )
          );
        }
      }
    }
  }
  // incase of leaf.
  else if (
    node.parentId === null &&
    node.globalMessages !== undefined &&
    node.globalMessages.length > 0
  ) {
    processedNode = [processedNode];
    for (let x = 0; x < node.globalMessages.length; x++) {
      processedNode.push(
        ConvertingJsonToRequiredFormat(node.globalMessages[x])
      );
    }
  }
  return processedNode;
};
