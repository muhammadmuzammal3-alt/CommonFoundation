import React, { useState, useEffect } from "react";
import { connect } from "react-redux";
import { Row, Col } from "reactstrap";
import Panel from "../Panel";
import ToolTip from "./ToolTip";
import { OPERATIONAL_STATUS } from "../../../../../../system";
import { systemActions } from "../../../../Redux/Actions";

const error = "/images/error_badge.png";
const allFine = "/images/allFine_badge.png";
const attention = "/images/attention_badge.png";
const outOfOrder = "/images/outOfOrder_badge.png";

const CondensedView = (props) => {
  const [date, setDate] = useState(new Date());

  useEffect(() => {
    if (props.console.consoleId === props.updatedData.consoleId) {
      setDate(new Date());
    }
    //eslint-disable-next-line
  }, [props.updatedData]);

  return (
    <Panel
      minWidth="panel__condensed"
      date={date}
      setDate={setDate}
      console={props.console}
      currentViewType={props.currentViewType}
      setCurrentViewType={props.setCurrentViewType}
      handle={props.handle}
    >
      <Row>
        <Col>
          <div className="scrollable_console" dir='ltr'>
            <div className="condensed-view-wrap">
              <ul className="pl-0">
                {props.console.consoleServicePoints.map((servicePoint, i) => (
                  <li
                    key={`${props.console.consoleId}-${i}`}
                    className={
                      i < props.console.consoleServicePoints.length - 1
                        ? "condensed-view-list condensed-view-list-border"
                        : "condensed-view-list"
                    }
                    id={`condensed-tooltip-${props.console.consoleId}-${i}`}
                    onDoubleClick={() => props.setRowData(servicePoint)}
                  >
                    <div className="condensed-view-list-description">
                      {servicePoint.description}
                    </div>
                    <span className="condensed-view-list-icon">
                      {servicePoint.operationalStatusId ===
                        OPERATIONAL_STATUS.ALL_FINE ? (
                        <img
                          style={{ height: "20px", width: "20px" }}
                          src={allFine}
                          alt="working"
                        />
                      ) : servicePoint.operationalStatusId ===
                        OPERATIONAL_STATUS.ATTENTION ? (
                        <img
                          style={{ height: "20px", width: "20px" }}
                          src={attention}
                          alt="attention"
                        />
                      ) : servicePoint.operationalStatusId ===
                        OPERATIONAL_STATUS.ERRORS ? (
                        <img
                          style={{ height: "20px", width: "20px" }}
                          src={error}
                          alt="error"
                        />
                      ) : servicePoint.operationalStatusId ===
                        OPERATIONAL_STATUS.OUT_OF_ORDER ? (
                        <img
                          style={{ height: "20px", width: "20px" }}
                          src={outOfOrder}
                          alt="outOfOrder"
                        />
                      ) : (
                        ""
                      )}
                    </span>
                    <ToolTip
                      id={`condensed-tooltip-${props.console.consoleId}-${i}`}
                      servicePoint={servicePoint}
                    />
                  </li>
                ))}
              </ul>
            </div>
          </div>
        </Col>
      </Row>
    </Panel>
  );
};

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  setRowData: (rowData) => dispatch(systemActions.setRowData(rowData)),
});

// mapping action and store the function via props
export default connect(null, mapDispatchToProps)(CondensedView);
