import React, { useEffect } from "react";
import styled from "styled-components";
import { useTranslation } from "react-i18next";

const TreeLine = styled.button`
  font-family: Menlo, Consolas, monospace;
  background: none;
  color: inherit;
  border: none;
  display: flex;
  padding: 0;
  font: inherit;
  cursor: pointer;
  outline: inherit;
`;

function TreeItem({ item, funcs, rtl }) {
  const { selectedNodesHandler, toggleOpen, selectLeafsOnly } = funcs;
  const { t } = useTranslation("common");
  
  return (
    <>
      <li className="differ-border">
        <TreeLine>
          {item.inverseParent && item.inverseParent.length > 0 ? (
            <span className="mr-2">
              {item.isOpen ? (
                <span
                  className="d-flex middle-icon"
                  onClick={() => toggleOpen(item)}
                >
                  {rtl === "rtl" ? (
                    <>
                      <i className="align-text-top fas fa-folder-open "></i>
                      <i className="align-text-top fas fa-caret-down mr-1"></i>
                    </>
                  ) : (
                    <>
                      <i className="align-text-top fas fa-caret-down mr-1"></i>
                      <i className="align-text-top fas fa-folder-open "></i>
                    </>
                  )}
                </span>
              ) : (
                <span
                  className="d-flex middle-icon"
                  onClick={() => toggleOpen(item)}
                >
                  {rtl === "rtl" ? (
                    <>
                      <i className="align-text-top fas fa-folder "></i>
                      <i className="align-text-top fas fa-caret-left mr-1"></i>
                    </>
                  ) : (
                    <>
                      <i className="align-text-top fas fa-caret-right mr-1"></i>
                      <i className="align-text-top fas fa-folder "></i>
                    </>
                  )}
                </span>
              )}
            </span>
          ) : (
            <span className="mr-2">
              <i className="align-middle list-icon-size fas fa-circle"></i>
            </span>
          )}
          <span
            onClick={() => {
              if (selectLeafsOnly) {
                if (item.inverseParent && item.inverseParent.length < 1) {
                  selectedNodesHandler(item);
                }
              } else {
                selectedNodesHandler(item);
              }
            }}
          >
            {t(item.description)}
          </span>

          {item.isSelected ? (
            <span>
              <i className="ml-1 mt-1 fas fa-check-circle green-color" />
            </span>
          ) : (
            ""
          )}
        </TreeLine>
        {item.inverseParent && item.isOpen && (
          <TreeList
            item={item}
            selectableTree={item.inverseParent}
            funcs={funcs}
            rtl={rtl}
          />
        )}
      </li>
    </>
  );
}

function TreeList({ item, selectableTree, funcs, rtl }) {
  return (
    //Generate selectableTree
    <ul className="list-unstyled pl-4">
      {selectableTree.map((child, index) => (
        <TreeItem key={index} item={child} funcs={funcs} rtl={rtl} />
      ))}
    </ul>
  );
}

const SelectedView = (props) => {
  const {
    selectableTree,
    setSelectableTree,
    selectedNodes,
    setSelectedNodes,
    isMultiSelectionEnabled,
    openAllSelectedNodeAnssestors,
    selectLeafsOnly,
    rtl,
  } = props;

  const selectedNodesHandler = (node) => {
    if (isMultiSelectionEnabled) {
      //maintain selected nodes array

      if (selectedNodes.some((item) => item.id === node.id)) {
        //deleting

        let index = -1;
        for (let i = 0; i < selectedNodes.length; i++) {
          if (selectedNodes[i].id === node.id) {
            index = i;
          }
        }
        selectedNodes.splice(index, 1);
      } else {
        //checking weather array contain the id
        selectedNodes.push(node); //adding to array because value doesnt exists
      }

      setSelectedNodes(selectedNodes);
    } else {
      //maintain only single node
      selectedNodes[0] = node;
      setSelectedNodes(selectedNodes);
    }

    traverse(selectableTree);
    setSelectableTree([...selectableTree]);
  };

  const toggleOpen = (item) => {
    //open or close selected node sub selectableTree
    const newTree = [...selectableTree];
    item.isOpen = !item.isOpen;
    setSelectableTree(newTree);
  };

  const traverse = (selectableTree) => {
    selectableTree.forEach((x) => {
      if (selectedNodes.some((item) => item.id === x.id)) {
        x.isSelected = true;
      } else {
        x.isSelected = false;
      }
      if (x.inverseParent != null && x.inverseParent.length > 0) {
        traverse(x.inverseParent);
      }
    });
  };

  const unCollapseAllNodes = (selectableTree) => {
    selectableTree.forEach((x) => {
      x.isSelected = false;
      x.isOpen = false;

      if (x.inverseParent != null && x.inverseParent.length > 0) {
        unCollapseAllNodes(x.inverseParent);
      }
    });
  };

  const openSelectedNodeParents = (selectableTreeInFunction, id) => {
    selectableTreeInFunction.forEach((x) => {
      if (selectedNodes.some((item) => item.id === x.id)) {
        x.isSelected = true;
      }
      if (x.id === id) {
        x.isOpen = true;
        if (x.parentId !== null) {
          openSelectedNodeParents(selectableTree, x.parentId);
        }
        return;
      }
      if (x.inverseParent != null && x.inverseParent.length > 0) {
        openSelectedNodeParents(x.inverseParent, id);
      }
    });
  };

  useEffect(() => {
    if (selectLeafsOnly) {
      unCollapseAllNodes(selectableTree);
    }

    traverse(selectableTree);

    if (openAllSelectedNodeAnssestors && selectedNodes.length > 0) {
      openSelectedNodeParents(selectableTree, selectedNodes[0].id);
      setSelectableTree(selectableTree);
    }
    //eslint-disable-next-line
  }, []);

  useEffect(() => {
    traverse(selectableTree);
    //eslint-disable-next-line
  }, [selectedNodes]);

  const funcs = {
    selectableTree,
    setSelectableTree,
    toggleOpen,
    traverse,
    selectLeafsOnly,
    selectedNodesHandler,
  };

  return (
    <>
      <div className="menu-list">
        <TreeList
          selectableTree={[...selectableTree]}
          funcs={funcs}
          rtl={rtl}
        />
      </div>
    </>
  );
};

export default SelectedView;
