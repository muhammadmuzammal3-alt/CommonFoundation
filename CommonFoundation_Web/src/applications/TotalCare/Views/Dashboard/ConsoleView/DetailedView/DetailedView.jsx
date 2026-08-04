import React, { useState, useEffect } from "react";
import { Table } from "reactstrap";
import { connect } from "react-redux";
import { useTranslation } from "react-i18next";
import Panel from "../Panel";
import { systemActions } from "../../../../Redux/Actions";
import { OPERATIONAL_STATUS } from "../../../../../../system";
import { UTCToDateTimeFormatAudit } from "../../../../../../shared";

const error = "/images/error_badge.png";
const allFine = "/images/allFine_badge.png";
const attention = "/images/attention_badge.png";
const outOfOrder = "/images/outOfOrder_badge.png";

const header = [
  { id: 0, title: "status_badge" },
  { id: 1, title: "sp_code" },
  { id: 2, title: "sp_description" },
  { id: 3, title: "sp_location" },
  { id: 4, title: "last_gm_created" },
  { id: 5, title: "last_open_gm_code" },
  { id: 6, title: "last_open_gm_description" },
  { id: 7, title: "last_open_dm_additional_data" },
];

const DetailedView = (props) => {
  const { t } = useTranslation("common");

  const [date, setDate] = useState(new Date());

  useEffect(() => {
    if (props.console.consoleId === props.updatedData.consoleId) {
      setDate(new Date());
    }
    //eslint-disable-next-line
  }, [props.updatedData]);

  return (
    <Panel
      minWidth="panel__detailed"
      date={date}
      setDate={setDate}
      console={props.console}
      currentViewType={props.currentViewType}
      setCurrentViewType={props.setCurrentViewType}
      handle={props.handle}
    >
      <div className="scrollable_console">
        <div className="table_wrap">
          <Table className="table table--bordered DetailedViewTable">
            <thead>
              <tr>
                {header.map((item) => (
                  <th key={item.id}>{t(item.title)}</th>
                ))}
              </tr>
            </thead>
            <tbody className="table table--bordered">
              {props.console.consoleServicePoints.map((servicePoint, index) => (
                <tr
                  key={index}
                  onDoubleClick={() => props.setRowData(servicePoint)}
                >
                  <td>
                    {servicePoint.operationalStatusId ===
                    OPERATIONAL_STATUS.ALL_FINE ? (
                      <img
                        className="dashboard__table-icon"
                        src={allFine}
                        alt="working"
                      />
                    ) : servicePoint.operationalStatusId ===
                      OPERATIONAL_STATUS.ATTENTION ? (
                      <img
                        className="dashboard__table-icon"
                        src={attention}
                        alt="attention"
                      />
                    ) : servicePoint.operationalStatusId ===
                      OPERATIONAL_STATUS.ERRORS ? (
                      <img
                        className="dashboard__table-icon"
                        src={error}
                        alt="error"
                      />
                    ) : servicePoint.operationalStatusId ===
                      OPERATIONAL_STATUS.OUT_OF_ORDER ? (
                      <img
                        className="dashboard__table-icon"
                        src={outOfOrder}
                        alt="outOfOrder"
                      />
                    ) : (
                      ""
                    )}
                  </td>
                  <td>{servicePoint.code}</td>
                  <td>{servicePoint.description}</td>
                  <td>{servicePoint.location}</td>
                  <td>
                    {servicePoint.lastGlobalMessageCreatedOn
                      ? UTCToDateTimeFormatAudit(
                          servicePoint.lastGlobalMessageCreatedOn
                        )
                      : ""}
                  </td>
                  <td>{servicePoint.lastOpenGlobalMessageCode}</td>
                  <td>{servicePoint.lastOpenGlobalMessageDescription}</td>
                  <td>{servicePoint.lastOpenGlobalMessageAdditionalData}</td>
                </tr>
              ))}
            </tbody>
          </Table>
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
export default connect(null, mapDispatchToProps)(DetailedView);
