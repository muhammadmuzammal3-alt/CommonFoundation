import React, { useState, useEffect } from "react";
import { connect } from "react-redux";
import Panel from "../Panel";
import ToolTip from "./ToolTip";
import { systemActions } from "../../../../Redux/Actions";
import { OPERATIONAL_STATUS } from "../../../../../../system";

const error = "/images/error_icon.png";
const allFine = "/images/allFine_icon.png";
const attention = "/images/attention_icon.png";
const outOfOrder = "/images/outOfOrder_icon.png";

const IconBasedView = (props) => {
  const [date, setDate] = useState(new Date());

  useEffect(() => {
    if (props.console.consoleId === props.updatedData.consoleId) {
      setDate(new Date());
    }
    //eslint-disable-next-line
  }, [props.updatedData]);

  return (
    <Panel
      minWidth="panel___icon"
      date={date}
      setDate={setDate}
      console={props.console}
      currentViewType={props.currentViewType}
      setCurrentViewType={props.setCurrentViewType}
      handle={props.handle}
    >
      <div className="scrollable_console">
        <div className="icon_based_view_wrap">
          <div className="icon_based_view_items">
            {props.console.consoleServicePoints.map((servicePoint, i) => (
              <div
                key={`${props.console.consoleId}-${i}`}
                className="icon_based_view_item"
                onDoubleClick={() => props.setRowData(servicePoint)}
              >
                <div>
                  {servicePoint.operationalStatusId ===
                    OPERATIONAL_STATUS.ALL_FINE ? (
                    <img
                      className="icon_based_view_icon"
                      src={allFine}
                      alt="working"
                    />
                  ) : servicePoint.operationalStatusId ===
                    OPERATIONAL_STATUS.ATTENTION ? (
                    <img
                      className="icon_based_view_icon"
                      src={attention}
                      alt="attention"
                    />
                  ) : servicePoint.operationalStatusId ===
                    OPERATIONAL_STATUS.ERRORS ? (
                    <img
                      className="icon_based_view_icon"
                      src={error}
                      alt="error"
                    />
                  ) : servicePoint.operationalStatusId ===
                    OPERATIONAL_STATUS.OUT_OF_ORDER ? (
                    <img
                      className="icon_based_view_icon"
                      src={outOfOrder}
                      alt="outOfOrder"
                    />
                  ) : (
                    ""
                  )}
                  <div className="icon_based_view_item_img_wrap ">
                    <img
                      id={`tooltip-${props.console.consoleId}-${i}`}
                      className="icon_based_view_item_img"
                      src={"/images/sample2.png"}
                      alt=""
                    />
                  </div>
                </div>
                <p>{servicePoint.description}</p>
                <ToolTip
                  id={`tooltip-${props.console.consoleId}-${i}`}
                  servicePoint={servicePoint}
                />
              </div>
            ))}
          </div>
        </div>
      </div>
    </Panel>
  );
};

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  setRowData: (rowData) => dispatch(systemActions.setRowData(rowData)),
});

// mapping action and store the function via props
export default connect(null, mapDispatchToProps)(IconBasedView);
