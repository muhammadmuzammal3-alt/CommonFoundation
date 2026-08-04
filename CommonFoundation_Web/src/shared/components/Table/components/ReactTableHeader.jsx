import React from "react";
import SortIcon from "mdi-react/SortIcon";
import { useTranslation } from "react-i18next";
import SortAscendingIcon from "mdi-react/SortAscendingIcon";
import SortDescendingIcon from "mdi-react/SortDescendingIcon";
import { DragDropContext, Droppable, Draggable } from "react-beautiful-dnd";

const getItemStyle = ({ isDragging, isDropAnimating }, draggableStyle) => ({
  ...draggableStyle,
  cursor: "grab",
  userSelect: "none",
  // change background colour if dragging
  background: isDragging ? "#24D6A3" : "inherit",

  ...(!isDragging && { transform: "translate(0,0)" }),
  ...(isDropAnimating && { transitionDuration: "0.001s" }),
});

const Header = ({ column, isSorting }) => {
  const { t } = useTranslation("common");

  return (
    <span className="d-flex space-wrap">
      {typeof column.render("Header") === "string"
        ? t(column.render("Header"))
        : column.render("Header")}

      {(t(column.render("Header")) !== t("actions") && column.canSort) && (
        isSorting === undefined
      ) && (
        <Sorting column={column} />
      )}
    </span>
  );
};

const Sorting = ({ column }) => (
  <div className="ml-1" {...column.getSortByToggleProps()}>
    <span className="react-table__column-header sortable">
      {column.isSortedDesc === undefined ? (
        <SortIcon />
      ) : column.isSortedDesc ? (
        <SortDescendingIcon />
      ) : (
        <SortAscendingIcon />
      )}
    </span>
  </div>
);

const ReactTableHeader = (props) => {
  const currentColOrder = React.useRef();

  const { allColumns, setColumnOrder, headerGroups, setColumnOrderToSend ,isSorting} =
    props;

    return (
    <thead className="thead th">
      {headerGroups.map((headerGroup, index) => (
        <DragDropContext
          key={index}
          onDragStart={() => {
            currentColOrder.current = allColumns.map((o) => o.id);
          }}
          onDragUpdate={(dragUpdateObj) => {
            const colOrder = [...currentColOrder.current];
            const sIndex = dragUpdateObj.source.index;
            const dIndex =
              dragUpdateObj.destination && dragUpdateObj.destination.index;

            if (
              typeof sIndex === "number" &&
              typeof dIndex === "number" &&
              dIndex !== 0 &&
              dIndex !== 1
            ) {
              colOrder.splice(sIndex, 1);
              colOrder.splice(dIndex, 0, dragUpdateObj.draggableId);
              setColumnOrder(colOrder);
            }
          }}
          onDragEnd={() => {
            setColumnOrderToSend();
          }}
        >
          <Droppable droppableId="droppable" direction="horizontal">
            {(droppableProvided) => (
              <tr
                {...headerGroup.getHeaderGroupProps()}
                ref={droppableProvided.innerRef}
                className="react-table thead tr"
              >
                {headerGroup.headers.map((column, mapindex) => (
                  <Draggable
                    key={column.id}
                    draggableId={column.id}
                    index={mapindex}
                    isDragDisabled={!column.accessor}
                  >
                    {(provided, snapshot) => (
                      <th
                        {...column.getHeaderProps()}
                        className="thead tr wordbreak-audit"
                      >
                        <div
                          {...provided.draggableProps}
                          {...provided.dragHandleProps}
                          ref={provided.innerRef}
                          style={{
                            ...getItemStyle(
                              snapshot,
                              provided.draggableProps.style
                            ),
                            // ...style
                          }}
                        >
                          <Header column={column} isSorting={isSorting}/>
                        </div>
                      </th>
                    )}
                  </Draggable>
                ))}
              </tr>
            )}
          </Droppable>
        </DragDropContext>
      ))}
    </thead>
  );
};

export default ReactTableHeader;
