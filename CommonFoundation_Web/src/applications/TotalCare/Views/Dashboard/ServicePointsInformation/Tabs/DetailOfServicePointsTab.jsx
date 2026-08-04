import React from "react";
import { Row, Container, Col } from "reactstrap";
import { allSharedComponents } from "../../../../../../shared";

//You can extract any shared component needed from here.
const { ReactTableWithoutPagination } = allSharedComponents;

const DetailOfServicePointsTab = (props) => {

    const TableConfiguration = {
        actionColumn: false,
        edit: false,
        delete: false,
        view: false,
        checkboxColumn: false,
    };

    const headers = [
        {
            id: "name",
            Header: "name",
            accessor: "name",
        },
        {
            id: "code",
            Header: "code",
            accessor: "code",
        },
        {
            id: "messageCatalogue.name",
            Header: "message_catalogue",
            accessor: "messageCatalogue.name",
        },
        {
            id: "ipAddress",
            Header: "ip_address",
            accessor: "ipAddress",
        },
        {
            id: "computerName",
            Header: "computer_name",
            accessor: "computerName",
        },
        {
            id: "inactivationDate",
            Header: "inactivation_date",
            accessor: "inactivationDate",
        },
        {
            id: "holidayProfile.name",
            Header: "holiday_profile",
            accessor: "holidayProfile.name",
        },
        {
            id: "location.name",
            Header: "location",
            accessor: "location.name",
        },
        {
            id: "workingSchedule.name",
            Header: "working_schedule",
            accessor: "workingSchedule.name",
        },
        {
            id: "inactivationReason.name",
            Header: "inactivation_reason",
            accessor: "inactivationReason.name",
        },
        {
            id: "machine.serialNumber",
            Header: "machine",
            accessor: "machine.serialNumber",
        },
    ];

    return (
        <Container>
            <Row>
                <Col>
                    <ReactTableWithoutPagination
                        columns={[...headers]}
                        data={[props.model.servicePoint]}
                        tableConfiguration={TableConfiguration}
                        itemName=""
                    />
                </Col>
            </Row>
        </Container>)
};

export default DetailOfServicePointsTab;
