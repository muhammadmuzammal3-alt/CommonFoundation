import React, { useState, useEffect } from "react";
import { connect } from "react-redux";
import { useTranslation } from "react-i18next";
import { Container, Row, Col, Button, ButtonGroup } from "reactstrap";
import { filterTypesConstant } from "../../../Constants";
import { userGroupActions } from "../../../Redux/Actions";
import {
  GLOBAL_TABLE_ACTIONS,
  SCREEN_ELEMENT_TYPES,
} from "../../../../../system";
import { toast } from "react-toastify";
import { allSharedComponents, customToast } from "../../../../../shared";

//You can extract any shared component needed from here.
const { Protect, DragableModal, ReactTableWithoutPagination } =
  allSharedComponents;

let selectedUserRows = [];
const UserTab = (props) => {
  const { t } = useTranslation("common");

  const [modal, setModal] = useState(false);
  const [, setselectedRow] = useState({ id: 0, value: false });

  const [users, setUsers] = useState([]);
  const [uniqueUsers, setUniqueUsers] = useState([]);

  const TableConfiguration = {
    actionColumn: true,
    edit: false,
    delete: true,
    view: false,
    checkboxColumn: false,
  };

  const newTableConfiguration = {
    actionColumn: false,
    edit: false,
    delete: false,
    view: false,
    checkboxColumn: true,
    filter: true,
  };

  const usersHeaders = [
    {
      id: "userName",
      Header: "users_user_name",
      accessor: "userName",
      type: filterTypesConstant.TEXT,
      relational: filterTypesConstant.NONRELATIONAL,
    },

    {
      id: "userType_name",
      Header: "user_types",
      accessor: "userType.name",
      type: filterTypesConstant.TEXT,
      relational: filterTypesConstant.RELATIONAL,
    },
    {
      id: "organization_name",
      Header: "organizations",
      accessor: "organization.name",
      type: filterTypesConstant.TEXT,
      relational: filterTypesConstant.RELATIONAL,
    },
  ];

  const toggle = () => {
    setModal(!modal);
  };

  const setSelectedUserRows = (data) => {
    selectedUserRows = data;
  };

  const resetModalData = () => {
    selectedUserRows = [];
    setselectedRow({ id: 0, value: false });
  };

  const getColumnData = (data, action) => {
    if (action === GLOBAL_TABLE_ACTIONS.DELETE) {
      const remainingData = users.filter((x) => x.id !== data.id);
      props.setAssociatedUsers(remainingData);

      const uniqueUsers = props.allUsers.filter((f) =>
        remainingData.every((u) => u.id !== f.id)
      );
      setUniqueUsers(uniqueUsers);
    }
  };

  const handleSubmit = () => {
    if (selectedUserRows.length < 1) {
      customToast(t("please_select_user"), toast.TYPE.ERROR);
      return;
    }

    let updatedUsers = [];
    props.allUsers.forEach((user) => {
      if (selectedUserRows.includes(user.id)) {
        updatedUsers.push(user);
      }
    });

    updatedUsers = [...updatedUsers, ...props.users];

    const uniqueUsers = props.allUsers.filter((f) =>
      updatedUsers.every((u) => u.id !== f.id)
    );

    setUniqueUsers(uniqueUsers);
    props.setAssociatedUsers(updatedUsers);

    toggle(false);
    resetModalData();
  };

  useEffect(() => {
    setUsers([...props.users]);
  }, [props.users]);

  useEffect(() => {
    let uniqueUsers = [];
    if (props.users.length > 0) {
      uniqueUsers = props.allUsers.filter((f) =>
        [...props.users].every((u) => u.id !== f.id)
      );
      setUniqueUsers(uniqueUsers);
    } else {
      setUniqueUsers(props.allUsers);
    }
    //eslint-disable-next-line
  }, [props.users, props.allUsers]);

  return (
    <>
      <div className="role-card p-2">
        <div className="row m-0">
          <div className="col">
            <ButtonGroup className="pull-right">
              <Protect
                itemType={SCREEN_ELEMENT_TYPES.FIELD}
                itemName="btn_addUser"
              >
                <Button
                  disabled={props.model.disabled}
                  color="success"
                  onClick={() => {
                    toggle(true);
                  }}
                >
                  <i className="fa  fa-plus" />
                </Button>
              </Protect>
            </ButtonGroup>
          </div>
        </div>
        <Protect itemType={SCREEN_ELEMENT_TYPES.TABLE} itemName="usersTab_grid">
          <ReactTableWithoutPagination
            disabled={props.model.disabled}
            getData={getColumnData}
            columns={[...usersHeaders]}
            data={[...users]}
            tableConfiguration={TableConfiguration}
            itemName="btn_deleteUser"
          />
        </Protect>
      </div>
      <DragableModal
        classHandle="second-handle"
        size="lg"
        toggle={toggle}
        modal={modal}
        headerTitle={t("users")}
      >
        <Container>
          <Row>
            <Col>
              <div className="form-height-without-tabs scrollable">
                <ReactTableWithoutPagination
                  nestedModal
                  getData={getColumnData}
                  columns={[...usersHeaders]}
                  data={[...uniqueUsers]}
                  tableConfiguration={newTableConfiguration}
                  setSelectedMachineRows={setSelectedUserRows}
                />
              </div>
              <hr />
              <Protect
                itemType={SCREEN_ELEMENT_TYPES.BUTTON}
                itemName="btn_submit"
              >
                <Button
                  type="submit"
                  className="submit-button"
                  color="success"
                  onClick={() => {
                    handleSubmit();
                  }}
                  disabled={props.model.disabled}
                >
                  {t("submit")}
                </Button>
              </Protect>
            </Col>
          </Row>
        </Container>
      </DragableModal>
    </>
  );
};

// Mapping the component's props to the reducer's state
const mapStateToProps = (state) => ({
  allUsers: state.user.allUsers,
  users: state.userGroup.users,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  setAssociatedUsers: (data) =>
    dispatch(userGroupActions.setAssociatedUsers(data)),
});

// mapping actions via props
export default connect(mapStateToProps, mapDispatchToProps)(UserTab);
