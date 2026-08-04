import React, { useState, useEffect } from "react";
import { connect } from "react-redux";
import { useTranslation } from "react-i18next";
import { Col, Container, Row } from "reactstrap";
import { DragDropContext, Droppable, Draggable } from "react-beautiful-dnd";
import { GENERIC_CRUD } from "../../../../system";
import { dashboardConstants } from "../../Constants";
import { allSharedComponents } from "../../../../shared";
import ConsoleViewType from "./ConsoleView/ConsoleViewType";
import { dashboardActions, systemActions } from "../../Redux/Actions";
import ServicePointsInfoModal from "./ServicePointsInformation/ServicePointsInfoModal";

const getItemStyle = ({ isDragging, isDropAnimating }, draggableStyle, mapindex) => ({
  ...draggableStyle,
  userSelect: "none",
  cursor: isDragging ? "grab" : "default",
  // change background colour if dragging
  background: "inherit",
  zIndex: 98 - mapindex,

  ...(!isDragging && { transform: "translate(0,0)" }),
  ...(isDropAnimating && { transitionDuration: "0.001s" }),
});

//You can extract any shared component needed from here.
const { DragableModal, ScreenTitle } = allSharedComponents;
const { COMPONENT_NAME, ALL_CONSOLES_DATA } = dashboardConstants;
const { RETRIEVE_All } = GENERIC_CRUD;

const Dashboard = (props) => {
  const { t } = useTranslation("common");

  const currentConsoleOrder = React.useRef();

  //You can Extract any data OR Function that this component receive as PROPS
  const { rowData, setRowData, allConsolesData, refreshConsoleData } = props;

  const [consoleData, setConsoleData] = useState([]);
  const [updatedData, ] = useState({});

  const [model, setmodel] = useState({});

  const [formModal, setFormModal] = useState(false);
  const toggle = () => {
    setFormModal(!formModal); //Used to toggle Modal Form of screen.
  };

  useEffect(() => {
    props.getAllConsolesData();
    // eslint-disable-next-line
  }, []);

  useEffect(() => {
    setConsoleData(allConsolesData)
  }, [allConsolesData])

  //Whenever user double click this useEffect update the form with
  //selected row data and open the modal
  useEffect(() => {
    if (rowData !== null) {
      const object = { ...rowData };
      toggle(true);
      setmodel(object);
      setRowData(null);
    }
    //eslint-disable-next-line
  }, [rowData]);

  useEffect(() => {
    var tempData = consoleData;
    for (var i in tempData) {
      if (tempData[i].consoleId === refreshConsoleData.consoleId) {
        tempData[i] = refreshConsoleData;
        break; //Stop this loop, we found it!
      }
    }
    props.setAllConsolesData(tempData);
    // eslint-disable-next-line
  }, [refreshConsoleData]);

  useEffect(() => {
    var tempData = consoleData;

    for (var i in tempData) {
      if (tempData[i].consoleId === updatedData.consoleId) {
        tempData[i] = updatedData;
        break; //Stop this loop, we found it!
      }
    }

    props.setAllConsolesData([...tempData]);
    // eslint-disable-next-line
  }, [updatedData]);

  const updateConsoleOrder = (newConsoleOrder) => {
    var result = [];
    var data = [...consoleData];
    var newIds = newConsoleOrder.map((item) => parseInt(item));

    data.forEach(function (a) {
      result[newIds.indexOf(a.consoleId)] = a;
    });

    props.setAllConsolesData(result);
  };

  const saveOrderPreferences = () => {
    var orderToSend = consoleData.map((item) => item.consoleId);
    props.updateConsoleOrderPreference({ ids: orderToSend });
  };

  return (
      <Container className="dashboard position-relative dashboard-background dashboard_height">
        <Row className="mb-3">
          <Col md={12}>
            <ScreenTitle
              type={RETRIEVE_All + ALL_CONSOLES_DATA}
              componentName={COMPONENT_NAME}
              componentTitle={"dashboard"}
            />
          </Col>
        </Row>
        <DragDropContext
          onDragStart={() => {
            currentConsoleOrder.current = consoleData.map(
              (o) => o.consoleId
            );
          }}
          onDragUpdate={(dragUpdateObj) => {
            const consoleOrder = [...currentConsoleOrder.current];
            const sIndex = dragUpdateObj.source.index;
            const dIndex =
              dragUpdateObj.destination && dragUpdateObj.destination.index;

            if (typeof sIndex === "number" && typeof dIndex === "number") {
              consoleOrder.splice(sIndex, 1);
              consoleOrder.splice(dIndex, 0, dragUpdateObj.draggableId);
              updateConsoleOrder(consoleOrder);
            }
          }}
          onDragEnd={() => {
            saveOrderPreferences();
          }}
        >
          <Droppable droppableId="droppable" direction="vertical">
            {(droppableProvided) => (
              <div
                className="dashboard_panel_wrap"
                ref={droppableProvided.innerRef}
              >
                {consoleData.map((console, mapindex) => (
                  <Draggable
                    key={console.consoleId}
                    draggableId={console.consoleId.toString()}
                    index={mapindex}
                    isDragDisabled={!console.consoleId}
                  >
                    {(provided, snapshot) => (
                      <div
                        {...provided.draggableProps}
                        ref={provided.innerRef}
                        style={{
                          ...getItemStyle(
                            snapshot,
                            provided.draggableProps.style,
                            mapindex,
                          ),
                          // ...style
                        }}
                      >
                        <ConsoleViewType
                          items={console}
                          updatedData={updatedData}
                          handle={provided.dragHandleProps}
                        />
                      </div>
                    )}
                  </Draggable>
                ))}
              </div>
            )}
          </Droppable>
        </DragDropContext>
        <DragableModal
          classHandle="handle"
          size="lg"
          toggle={toggle}
          modal={formModal}
          headerTitle={t("service_points_information")}
        >
          <ServicePointsInfoModal model={model} />
        </DragableModal>
      </Container>
  );
};

const mapStateToProps = (state) => ({
  rowData: state.system.rowData,
  allConsolesData: state.dashboard.allConsolesData,
  refreshConsoleData: state.dashboard.refreshConsoleData,
  jwt: state.authentication.jwt,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  getAllConsolesData: () => dispatch(dashboardActions.getAllConsolesData()),
  updateConsoleOrderPreference: (data) =>
    dispatch(dashboardActions.updateConsoleOrderPreference(data)),
  setAllConsolesData: (data) =>
    dispatch(dashboardActions.setAllConsolesData(data)),
  setRowData: (rowData) => dispatch(systemActions.setRowData(rowData)),
  getRefreshConsoleData: (data) =>
    dispatch(dashboardActions.getRefreshConsoleData(data)),
});

// mapping actions via props
export default connect(mapStateToProps, mapDispatchToProps)(Dashboard);
