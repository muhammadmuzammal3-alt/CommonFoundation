import React from "react";
import { Col, Container, Row } from "reactstrap";
import { TimestampToDateFormat } from "../../../../../shared";
import ExpendableRowTable from "../../../../../shared/components/ExpandedTable/ExpendableRowTable";

const ServicePointServiceUptimePerDayTab = (props) => {
  const tableHeaders = [
    {
      id: "date",
      Header: "service_availability_date",
      accessor: "date",
      Cell: ({ row }) =>
        row.canExpand ? (
          <span
            {...row.getToggleRowExpandedProps({
              style: { paddingLeft: `${row.depth * 2}rem` },
            })}
          >
            {row.isExpanded ? (
              <span className="d-flex align-items-center">
                <i
                  className="fas fa-caret-down mr-2"
                  style={{ fontSize: "20px" }}
                />
                {TimestampToDateFormat(row.original.date)}
              </span>
            ) : (
              <span className="d-flex align-items-center">
                <i
                  className="fas fa-caret-right mr-2"
                  style={{ fontSize: "20px" }}
                />
                {TimestampToDateFormat(row.original.date)}
              </span>
            )}
          </span>
        ) : null,
    },
    {
      id: "serviceName",
      Header: "service_availability_service",
      accessor: "serviceName",
    },
    {
      id: "expectedOperationTime",
      Header: "service_availability_expected_operation_time",
      accessor: "expectedOperationTime",
    },
    {
      id: "actualOperationTime",
      Header: "service_availability_actual_operation_time",
      accessor: "actualOperationTime",
    },
    {
      id: "uptime",
      Header: "service_availability_uptime",
      accessor: "uptime",
    },
  ];

  return (
    <Container>
      <Row>
        <Col>
          <div className="table react-table table-striped table-hover vertical__tabs__table">
            <ExpendableRowTable
              columns={[...tableHeaders]}
              data={[...props.servicePointServiceUptimePerDay]}
            />
          </div>
        </Col>
      </Row>
    </Container>
  );
};

export default ServicePointServiceUptimePerDayTab;
